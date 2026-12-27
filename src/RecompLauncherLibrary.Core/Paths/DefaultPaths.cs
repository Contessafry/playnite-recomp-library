using System.IO;
using RecompLauncherLibrary.Core.Abstractions;
using RecompLauncherLibrary.Core.Models;

namespace RecompLauncherLibrary.Core.Paths
{
    public static class DefaultPaths
    {
        public const string LauncherFolderName = "RecompLauncher";
        public const string LauncherFileName = "recomplauncher.exe";
        public const string DataFolderName = "com.recomplauncher.app";
        public const string LibraryFileName = "library.json";
        public const string CoversFolderName = "covers";

        public static string GetDefaultLauncherPath(IEnvironmentProvider environment)
        {
            var local = environment != null ? environment.GetLocalApplicationDataDirectory() : string.Empty;
            return Path.Combine(local ?? string.Empty, LauncherFolderName, LauncherFileName);
        }

        public static string GetDefaultLibraryJsonPath(IEnvironmentProvider environment)
        {
            var appData = environment != null ? environment.GetApplicationDataDirectory() : string.Empty;
            return Path.Combine(appData ?? string.Empty, DataFolderName, LibraryFileName);
        }

        public static string ResolveLauncherPath(RecompLauncherLibrarySettings settings, IEnvironmentProvider environment)
        {
            if (settings != null && !string.IsNullOrWhiteSpace(settings.LauncherPath))
            {
                return settings.LauncherPath.Trim();
            }

            return GetDefaultLauncherPath(environment);
        }

        public static string ResolveLibraryJsonPath(RecompLauncherLibrarySettings settings, IEnvironmentProvider environment)
        {
            if (settings != null && !string.IsNullOrWhiteSpace(settings.LibraryJsonPath))
            {
                return settings.LibraryJsonPath.Trim();
            }

            return GetDefaultLibraryJsonPath(environment);
        }

        public static string GetDataDirectory(string libraryJsonPath)
        {
            if (string.IsNullOrWhiteSpace(libraryJsonPath))
            {
                return string.Empty;
            }

            return Path.GetDirectoryName(libraryJsonPath) ?? string.Empty;
        }

        public static string GetCoversDirectory(string libraryJsonPath)
        {
            var dataDir = GetDataDirectory(libraryJsonPath);
            if (string.IsNullOrEmpty(dataDir))
            {
                return string.Empty;
            }

            return Path.Combine(dataDir, CoversFolderName);
        }
    }
}
