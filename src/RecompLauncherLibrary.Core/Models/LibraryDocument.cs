using System.Collections.Generic;

namespace RecompLauncherLibrary.Core.Models
{
    public sealed class LibraryDocument
    {
        public int Format { get; set; }

        public List<InstalledGame> Installed { get; set; } = new List<InstalledGame>();
    }
}
