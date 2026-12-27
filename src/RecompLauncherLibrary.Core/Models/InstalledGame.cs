using System.Collections.Generic;

namespace RecompLauncherLibrary.Core.Models
{
    /// <summary>
    /// One installed title from RecompLauncher library.json format 4.
    /// Large <c>files[]</c> arrays are intentionally omitted.
    /// </summary>
    public sealed class InstalledGame
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Repo { get; set; }

        public string Tag { get; set; }

        public string Version { get; set; }

        public string Path { get; set; }

        public string Exe { get; set; }

        public ulong Size { get; set; }

        public bool Verified { get; set; }

        public ulong InstalledAt { get; set; }

        public ulong UpdatedAt { get; set; }

        public ulong PlayedSecs { get; set; }

        public ulong LastPlayed { get; set; }

        public string SetUp { get; set; }

        public List<string> PrepareDone { get; set; } = new List<string>();
    }
}
