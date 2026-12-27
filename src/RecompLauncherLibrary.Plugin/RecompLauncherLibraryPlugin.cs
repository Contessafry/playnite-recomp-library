using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Import;
using RecompLauncherLibrary.Core.IO;
using RecompLauncherLibrary.Core.Launch;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Paths;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace RecompLauncherLibrary
{
    public class RecompLauncherLibraryPlugin : LibraryPlugin
    {
        private static readonly ILogger logger = LogManager.GetLogger();

        private readonly RecompLauncherLibrarySettingsViewModel settings;
        private readonly PhysicalFileSystem fileSystem = new PhysicalFileSystem();
        private readonly SystemEnvironmentProvider environment = new SystemEnvironmentProvider();
        private readonly RecompLauncherClient client;
        private readonly CatalogLoader catalogLoader;
        private ImportResult lastImport;

        public override Guid Id { get; } = Guid.Parse("b1479ada-8af1-4c8b-a2e1-c057eb4302a9");

        public override string Name => "RecompLauncher";

        public override string LibraryIcon => Path.Combine(GetPluginDirectory(), "icon.png");

        public override LibraryClient Client => client;

        public RecompLauncherLibraryPlugin(IPlayniteAPI api) : base(api)
        {
            settings = new RecompLauncherLibrarySettingsViewModel(this);
            client = new RecompLauncherClient(this);
            catalogLoader = new CatalogLoader(fileSystem);
            Properties = new LibraryPluginProperties
            {
                HasSettings = true
            };
        }

        internal RecompLauncherLibrarySettings Settings => settings.Settings;

        internal string ResolveLauncherPath()
        {
            return DefaultPaths.ResolveLauncherPath(settings.Settings, environment);
        }

        internal bool IsFullscreenMode()
        {
            try
            {
                return PlayniteApi?.ApplicationInfo?.Mode == ApplicationMode.Fullscreen;
            }
            catch (Exception ex)
            {
                logger.Warn(ex, "Unable to read Playnite application mode.");
                return false;
            }
        }

        internal string GetPluginDirectory()
        {
            try
            {
                return Path.GetDirectoryName(GetType().Assembly.Location) ?? string.Empty;
            }
            catch (Exception ex)
            {
                logger.Warn(ex, "Unable to resolve the plugin directory.");
                return string.Empty;
            }
        }

        public override IEnumerable<GameMetadata> GetGames(LibraryGetGamesArgs args)
        {
            var games = new List<GameMetadata>();
            try
            {
                var importer = new LibraryImporter(fileSystem, environment, catalogLoader);
                var imported = importer.Import(settings.Settings);
                lastImport = imported;
                foreach (var warning in imported.Warnings)
                {
                    logger.Warn(warning);
                }

                foreach (var game in imported.Games)
                {
                    if (args?.CancelToken.IsCancellationRequested == true)
                    {
                        break;
                    }

                    games.Add(ToGameMetadata(game));
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to import the RecompLauncher library.");
            }

            return games;
        }

        public override IEnumerable<PlayController> GetPlayActions(GetPlayActionsArgs args)
        {
            if (args?.Game == null || args.Game.PluginId != Id)
            {
                yield break;
            }

            var launcherPath = ResolveLauncherPath();
            if (!fileSystem.FileExists(launcherPath))
            {
                logger.Error("RecompLauncher executable was not found: " + launcherPath);
                yield break;
            }

            var spec = LaunchSpecBuilder.ForPlay(launcherPath, args.Game.GameId, args.Game.InstallDirectory);
            yield return new AutomaticPlayController(args.Game)
            {
                Name = "Play",
                Type = AutomaticPlayActionType.File,
                Path = spec.Path,
                Arguments = spec.Arguments,
                WorkingDir = spec.WorkingDirectory,
                TrackingMode = TrackingMode.Directory,
                TrackingPath = spec.TrackingPath
            };
        }

        public override IEnumerable<InstallController> GetInstallActions(GetInstallActionsArgs args)
        {
            if (args?.Game == null || args.Game.PluginId != Id)
            {
                yield break;
            }

            yield return new RecompLauncherInstallController(args.Game, this);
        }

        public override IEnumerable<UninstallController> GetUninstallActions(GetUninstallActionsArgs args)
        {
            if (args?.Game == null || args.Game.PluginId != Id)
            {
                yield break;
            }

            yield return new RecompLauncherUninstallController(args.Game, this);
        }


        /// <summary>
        /// After a library update, applies catalog metadata once to RecompLauncher games that were
        /// already in the Playnite database. Existing values and manual edits are never replaced.
        /// </summary>
        public override void OnLibraryUpdated(Playnite.SDK.Events.OnLibraryUpdatedEventArgs args)
        {
            // OnLibraryUpdated runs on the UI thread; image downloads must not block it.
            Task.Run(() =>
            {
                try
                {
                    new CatalogMigration(this).Run();
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "Failed to apply RecompLauncher catalog metadata to existing games.");
                }
            });
        }

        internal ImportResult GetLibrarySnapshot()
        {
            var snapshot = lastImport;
            if (snapshot?.Catalog != null)
            {
                return snapshot;
            }

            snapshot = new LibraryImporter(fileSystem, environment, catalogLoader).Import(settings.Settings);
            lastImport = snapshot;
            return snapshot;
        }

        public override ISettings GetSettings(bool firstRunSettings)
        {
            return settings;
        }

        public override UserControl GetSettingsView(bool firstRunSettings)
        {
            return new RecompLauncherLibrarySettingsView();
        }

        private GameMetadata ToGameMetadata(ImportedGame game)
        {
            var metadata = new GameMetadata
            {
                GameId = game.GameId,
                Name = game.Name,
                IsInstalled = game.IsInstalled,
                InstallDirectory = game.InstallDirectory,
                InstallSize = game.InstallSize,
                Playtime = game.Playtime,
                LastActivity = game.LastActivity,
                Version = game.Version,
                Source = new MetadataNameProperty(game.Source ?? GameMetadataSource),
                Platforms = new HashSet<MetadataProperty>
                {
                    new MetadataSpecProperty(game.PlatformSpecId ?? "pc_windows")
                }
            };

            if (game.Links != null && game.Links.Count > 0)
            {
                metadata.Links = new List<Link>();
                foreach (var link in game.Links)
                {
                    if (link != null && !string.IsNullOrWhiteSpace(link.Url))
                    {
                        metadata.Links.Add(new Link(link.Name ?? "Repository", link.Url));
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(game.CoverImageUrl))
            {
                metadata.CoverImage = new MetadataFile(game.CoverImageUrl);
            }
            else if (!string.IsNullOrWhiteSpace(game.CoverImagePath))
            {
                metadata.CoverImage = new MetadataFile(game.CoverImagePath);
            }

            if (!string.IsNullOrWhiteSpace(game.BackgroundImageUrl))
            {
                metadata.BackgroundImage = new MetadataFile(game.BackgroundImageUrl);
            }

            if (!string.IsNullOrWhiteSpace(game.IconUrl))
            {
                metadata.Icon = new MetadataFile(game.IconUrl);
            }

            if (!string.IsNullOrWhiteSpace(game.Description))
            {
                metadata.Description = game.Description;
            }

            if (game.ReleaseDate.HasValue)
            {
                metadata.ReleaseDate = new ReleaseDate(game.ReleaseDate.Value);
            }

            metadata.Genres = ToProperties(game.Genres);
            metadata.Developers = ToProperties(game.Developers);
            metadata.Publishers = ToProperties(game.Publishers);
            if (!string.IsNullOrWhiteSpace(game.Series))
            {
                metadata.Series = new HashSet<MetadataProperty> { new MetadataNameProperty(game.Series) };
            }

            if (game.IsInstalled)
            {
                var launcherPath = ResolveLauncherPath();
                var spec = LaunchSpecBuilder.ForPlay(launcherPath, game.GameId, game.InstallDirectory);
                metadata.GameActions = new List<GameAction>
                {
                    new GameAction
                    {
                        Name = "Play",
                        Type = GameActionType.File,
                        Path = spec.Path,
                        Arguments = spec.Arguments,
                        WorkingDir = spec.WorkingDirectory,
                        IsPlayAction = true,
                        TrackingMode = TrackingMode.Directory,
                        TrackingPath = spec.TrackingPath
                    }
                };
            }

            return metadata;
        }

        /// <summary>
        /// Supplies catalog metadata for games already in the library when the user runs a metadata download.
        /// Fields that already have a value are left untouched.
        /// </summary>
        public override LibraryMetadataProvider GetMetadataDownloader()
        {
            return new RecompLauncherMetadataProvider(this);
        }

        internal GameMetadata ToCatalogMetadata(ImportedGame game)
        {
            var metadata = new GameMetadata();
            if (game == null)
            {
                return metadata;
            }

            if (!string.IsNullOrWhiteSpace(game.Name))
            {
                metadata.Name = game.Name;
            }

            if (!string.IsNullOrWhiteSpace(game.Description))
            {
                metadata.Description = game.Description;
            }

            if (!string.IsNullOrWhiteSpace(game.CoverImageUrl))
            {
                metadata.CoverImage = new MetadataFile(game.CoverImageUrl);
            }

            if (!string.IsNullOrWhiteSpace(game.BackgroundImageUrl))
            {
                metadata.BackgroundImage = new MetadataFile(game.BackgroundImageUrl);
            }

            if (!string.IsNullOrWhiteSpace(game.IconUrl))
            {
                metadata.Icon = new MetadataFile(game.IconUrl);
            }

            if (game.ReleaseDate.HasValue)
            {
                metadata.ReleaseDate = new ReleaseDate(game.ReleaseDate.Value);
            }

            metadata.Genres = ToProperties(game.Genres);
            metadata.Developers = ToProperties(game.Developers);
            metadata.Publishers = ToProperties(game.Publishers);
            if (!string.IsNullOrWhiteSpace(game.Series))
            {
                metadata.Series = new HashSet<MetadataProperty> { new MetadataNameProperty(game.Series) };
            }

            return metadata;
        }

        private static HashSet<MetadataProperty> ToProperties(System.Collections.Generic.List<string> values)
        {
            if (values == null || values.Count == 0)
            {
                return null;
            }

            var set = new HashSet<MetadataProperty>();
            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    set.Add(new MetadataNameProperty(value));
                }
            }

            return set.Count == 0 ? null : set;
        }

        private const string GameMetadataSource = "RecompLauncher";
    }
}
