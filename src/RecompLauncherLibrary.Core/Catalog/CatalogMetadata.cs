using System;
using System.Collections.Generic;
using System.Globalization;
using RecompLauncherLibrary.Core.Models;

namespace RecompLauncherLibrary.Core.Catalog
{
    /// <summary>
    /// Copies catalog data onto an imported game. Missing catalog values are left empty so Playnite
    /// can fill them from other metadata sources.
    /// </summary>
    public static class CatalogMetadata
    {
        public static void Apply(ImportedGame game, CatalogEntry entry)
        {
            if (game == null || entry == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(entry.Game))
            {
                game.Name = entry.Game;
            }

            game.Description = entry.Description;
            game.CoverImageUrl = HttpUrlOrNull(entry.Cover);
            game.BackgroundImageUrl = HttpUrlOrNull(entry.Hero);
            game.IconUrl = HttpUrlOrNull(entry.Icon);
            game.Genres = new List<string>(entry.Genres);
            game.Developers = new List<string>(entry.Developers);
            game.Publishers = new List<string>(entry.Publishers);
            game.Series = entry.Series;
            game.ReleaseDate = ParseDate(entry.Released);
        }

        public static DateTime? ParseDate(string value)
        {
            if (!string.IsNullOrWhiteSpace(value) &&
                DateTime.TryParseExact(value.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            return null;
        }

        private static string HttpUrlOrNull(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value.Trim();
            return trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                   trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                ? trimmed
                : null;
        }
    }
}
