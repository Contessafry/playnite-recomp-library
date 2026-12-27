using System.Collections.Generic;
using RecompLauncherLibrary.Core.Catalog;

namespace RecompLauncherLibrary.Core.Models
{
    public sealed class ImportResult
    {
        public List<ImportedGame> Games { get; set; } = new List<ImportedGame>();

        public List<string> Warnings { get; set; } = new List<string>();

        /// <summary>Catalog used for this import, or null when unavailable. Also used to match by repo.</summary>
        public CatalogIndex Catalog { get; set; }

        /// <summary>Installed library entries by id, used to match existing Playnite games by repo.</summary>
        public Dictionary<string, InstalledGame> LibraryGames { get; set; } = new Dictionary<string, InstalledGame>(System.StringComparer.OrdinalIgnoreCase);
    }
}
