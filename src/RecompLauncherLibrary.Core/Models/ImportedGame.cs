using System;
using System.Collections.Generic;

namespace RecompLauncherLibrary.Core.Models
{
    /// <summary>
    /// Playnite-agnostic game record produced by the metadata builder.
    /// </summary>
    public sealed class ImportedGame
    {
        public string GameId { get; set; }

        public string Name { get; set; }

        public bool IsInstalled { get; set; }

        public string InstallDirectory { get; set; }

        public ulong? InstallSize { get; set; }

        public ulong Playtime { get; set; }

        public DateTime? LastActivity { get; set; }

        public string Version { get; set; }

        public string Source { get; set; }

        public string PlatformSpecId { get; set; }

        public List<ImportedLink> Links { get; set; } = new List<ImportedLink>();

        public string CoverImagePath { get; set; }

        /// <summary>Catalog cover URL; takes precedence over <see cref="CoverImagePath"/>.</summary>
        public string CoverImageUrl { get; set; }

        public string BackgroundImageUrl { get; set; }

        public string IconUrl { get; set; }

        public string Description { get; set; }

        public List<string> Genres { get; set; } = new List<string>();

        public List<string> Developers { get; set; } = new List<string>();

        public List<string> Publishers { get; set; } = new List<string>();

        public string Series { get; set; }

        public DateTime? ReleaseDate { get; set; }
    }

    public sealed class ImportedLink
    {
        public ImportedLink()
        {
        }

        public ImportedLink(string name, string url)
        {
            Name = name;
            Url = url;
        }

        public string Name { get; set; }

        public string Url { get; set; }
    }
}
