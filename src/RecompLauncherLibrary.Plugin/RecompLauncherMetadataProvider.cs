using Playnite.SDK;
using Playnite.SDK.Models;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Import;
using RecompLauncherLibrary.Core.IO;
using RecompLauncherLibrary.Core.Models;
using System;

namespace RecompLauncherLibrary
{
    internal sealed class RecompLauncherMetadataProvider : LibraryMetadataProvider
    {
        private static readonly ILogger logger = LogManager.GetLogger();

        private readonly RecompLauncherLibraryPlugin plugin;
        private readonly object sync = new object();
        private ImportResult library;

        public RecompLauncherMetadataProvider(RecompLauncherLibraryPlugin plugin)
        {
            this.plugin = plugin;
        }

        public override GameMetadata GetMetadata(Game game)
        {
            try
            {
                if (game == null || string.IsNullOrWhiteSpace(game.GameId))
                {
                    return null;
                }

                var imported = GetLibrary();
                if (imported?.Catalog == null)
                {
                    return null;
                }

                imported.LibraryGames.TryGetValue(game.GameId, out var libraryGame);
                var entry = imported.Catalog.Find(game.GameId, libraryGame?.Repo);
                if (entry == null)
                {
                    return null;
                }

                var existing = new ExistingGameState
                {
                    GameId = game.GameId,
                    Name = game.Name,
                    Description = game.Description,
                    HasCover = !string.IsNullOrEmpty(game.CoverImage),
                    HasBackground = !string.IsNullOrEmpty(game.BackgroundImage),
                    HasIcon = !string.IsNullOrEmpty(game.Icon),
                    HasGenres = game.GenreIds != null && game.GenreIds.Count > 0,
                    HasDevelopers = game.DeveloperIds != null && game.DeveloperIds.Count > 0,
                    HasPublishers = game.PublisherIds != null && game.PublisherIds.Count > 0,
                    HasSeries = game.SeriesIds != null && game.SeriesIds.Count > 0,
                    HasReleaseDate = game.ReleaseDate != null
                };

                return plugin.ToCatalogMetadata(ExistingGameMetadata.Build(existing, entry, libraryGame));
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to read RecompLauncher catalog metadata.");
                return null;
            }
        }

        private ImportResult GetLibrary()
        {
            lock (sync)
            {
                if (library == null)
                {
                    library = plugin.GetLibrarySnapshot();
                }

                return library;
            }
        }
    }
}
