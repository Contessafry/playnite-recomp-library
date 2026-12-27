using System.IO;

namespace RecompLauncherLibrary.Core.Abstractions
{
    /// <summary>
    /// File-system operations used by the importer so unit tests can run without touching disk.
    /// </summary>
    public interface IFileSystem
    {
        bool FileExists(string path);

        bool DirectoryExists(string path);

        /// <summary>
        /// Returns true when <paramref name="path"/> exists as a file or a directory.
        /// </summary>
        bool PathExists(string path);

        /// <summary>
        /// Reads a file while allowing concurrent writers and deleters, matching RecompLauncher's live library.json.
        /// </summary>
        byte[] ReadAllBytesShared(string path);
    }
}
