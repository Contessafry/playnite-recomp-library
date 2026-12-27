using System.IO;
using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.Paths
{
    public static class CoverArtLocator
    {
        private static readonly string[] Extensions = { ".png", ".jpg", ".jpeg", ".webp" };

        public static string FindCoverPath(string coversDirectory, string gameId, IFileSystem fileSystem)
        {
            if (fileSystem == null || string.IsNullOrWhiteSpace(coversDirectory) || string.IsNullOrWhiteSpace(gameId))
            {
                return null;
            }

            foreach (var extension in Extensions)
            {
                var candidate = Path.Combine(coversDirectory, gameId + extension);
                if (fileSystem.FileExists(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }
    }
}
