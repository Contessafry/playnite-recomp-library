using System;
using RecompLauncherLibrary.Core.Models;

namespace RecompLauncherLibrary.Core.Catalog
{
    /// <summary>
    /// What an existing Playnite game already has. Non-empty values are treated as user or earlier
    /// metadata choices and are never replaced.
    /// </summary>
    public sealed class ExistingGameState
    {
        public string GameId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool HasCover { get; set; }

        public bool HasBackground { get; set; }

        public bool HasIcon { get; set; }

        public bool HasGenres { get; set; }

        public bool HasDevelopers { get; set; }

        public bool HasPublishers { get; set; }

        public bool HasSeries { get; set; }

        public bool HasReleaseDate { get; set; }
    }

    /// <summary>
    /// Builds catalog metadata for a game already in the Playnite database, keeping every field that
    /// already has a value. The name is only replaced when it is still the name RecompLauncher
    /// imported (raw or cleaned library name), so a manual rename is kept.
    /// </summary>
    public static class ExistingGameMetadata
    {
        public static ImportedGame Build(ExistingGameState existing, CatalogEntry entry, InstalledGame libraryGame)
        {
            if (existing == null || entry == null)
            {
                return null;
            }

            var catalog = new ImportedGame { GameId = existing.GameId };
            CatalogMetadata.Apply(catalog, entry);

            var result = new ImportedGame { GameId = existing.GameId };
            if (!string.IsNullOrWhiteSpace(entry.Game) && IsUnmodifiedImportedName(existing.Name, libraryGame))
            {
                result.Name = entry.Game;
            }

            if (string.IsNullOrWhiteSpace(existing.Description))
            {
                result.Description = catalog.Description;
            }

            if (!existing.HasCover)
            {
                result.CoverImageUrl = catalog.CoverImageUrl;
            }

            if (!existing.HasBackground)
            {
                result.BackgroundImageUrl = catalog.BackgroundImageUrl;
            }

            if (!existing.HasIcon)
            {
                result.IconUrl = catalog.IconUrl;
            }

            if (!existing.HasGenres)
            {
                result.Genres = catalog.Genres;
            }

            if (!existing.HasDevelopers)
            {
                result.Developers = catalog.Developers;
            }

            if (!existing.HasPublishers)
            {
                result.Publishers = catalog.Publishers;
            }

            if (!existing.HasSeries)
            {
                result.Series = catalog.Series;
            }

            if (!existing.HasReleaseDate)
            {
                result.ReleaseDate = catalog.ReleaseDate;
            }

            return result;
        }

        public static bool IsUnmodifiedImportedName(string currentName, InstalledGame libraryGame)
        {
            if (string.IsNullOrWhiteSpace(currentName) || libraryGame == null)
            {
                return false;
            }

            var current = currentName.Trim();
            if (!string.IsNullOrWhiteSpace(libraryGame.Name) &&
                string.Equals(current, libraryGame.Name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(libraryGame.Name))
            {
                var cleaned = Naming.GameNameCleaner.Clean(libraryGame.Name);
                if (string.Equals(current, cleaned, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return string.Equals(current, libraryGame.Id, StringComparison.OrdinalIgnoreCase);
        }
    }
}
