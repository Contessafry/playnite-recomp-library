using System;
using RecompLauncherLibrary.Core.Abstractions;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Naming;
using RecompLauncherLibrary.Core.Paths;

namespace RecompLauncherLibrary.Core.Metadata
{
    public sealed class GameMetadataBuilder
    {
        public const string SourceName = "RecompLauncher";
        public const string WindowsPlatformSpecId = "pc_windows";

        private readonly IFileSystem fileSystem;

        public GameMetadataBuilder(IFileSystem fileSystem)
        {
            this.fileSystem = fileSystem;
        }

        public ImportedGame Build(
            InstalledGame game,
            BuildEvaluation evaluation,
            RecompLauncherLibrarySettings settings,
            string coversDirectory)
        {
            if (game == null)
            {
                throw new ArgumentNullException(nameof(game));
            }

            settings = settings ?? new RecompLauncherLibrarySettings();
            evaluation = evaluation ?? new BuildEvaluation();

            var imported = new ImportedGame
            {
                GameId = game.Id,
                Name = settings.UseCleanNames ? GameNameCleaner.Clean(game.Name) : (game.Name ?? game.Id),
                IsInstalled = evaluation.IsInstalled,
                InstallDirectory = game.Path,
                Source = SourceName,
                PlatformSpecId = WindowsPlatformSpecId,
                Version = !string.IsNullOrWhiteSpace(game.Version) ? game.Version : game.Tag
            };

            if (game.Size > 0)
            {
                imported.InstallSize = game.Size;
            }

            if (settings.SyncPlaytime)
            {
                if (game.PlayedSecs > 0)
                {
                    imported.Playtime = game.PlayedSecs;
                }

                if (game.LastPlayed > 0)
                {
                    imported.LastActivity = DateTimeOffset.FromUnixTimeSeconds((long)game.LastPlayed).LocalDateTime;
                }
            }

            var link = RepositoryLinkBuilder.TryCreate(game.Repo);
            if (link != null)
            {
                imported.Links.Add(link);
            }

            imported.CoverImagePath = CoverArtLocator.FindCoverPath(coversDirectory, game.Id, fileSystem);
            return imported;
        }
    }
}
