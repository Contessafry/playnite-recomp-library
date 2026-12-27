using System.Collections.Generic;

namespace RecompLauncherLibrary.Core.Catalog
{
    /// <summary>
    /// The subset of one pc-catalog.json app entry used for Playnite metadata.
    /// </summary>
    public sealed class CatalogEntry
    {
        public string Id { get; set; }

        public string Repo { get; set; }

        /// <summary>Original game title (catalog field <c>game</c>).</summary>
        public string Game { get; set; }

        public string Description { get; set; }

        public string Cover { get; set; }

        /// <summary>Catalog field <c>hero</c>, used as the Playnite background.</summary>
        public string Hero { get; set; }

        public string Icon { get; set; }

        public List<string> Genres { get; set; } = new List<string>();

        public List<string> Developers { get; set; } = new List<string>();

        public List<string> Publishers { get; set; } = new List<string>();

        /// <summary>Catalog field <c>about.released</c>, ISO date yyyy-MM-dd.</summary>
        public string Released { get; set; }

        public string Series { get; set; }
    }
}
