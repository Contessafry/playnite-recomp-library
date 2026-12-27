using System;

namespace RecompLauncherLibrary.Core.Launch
{
    public static class LaunchSpecBuilder
    {
        public static LaunchSpec ForPlay(string launcherPath, string gameId, string installDirectory)
        {
            return new LaunchSpec
            {
                Path = launcherPath,
                Arguments = LaunchArguments.ForPlay(gameId),
                WorkingDirectory = GetWorkingDirectory(launcherPath),
                TrackingPath = installDirectory,
                TrackInstallDirectory = true
            };
        }

        public static LaunchSpec ForClient(string launcherPath, bool fullscreen)
        {
            return new LaunchSpec
            {
                Path = launcherPath,
                Arguments = LaunchArguments.ForClient(fullscreen),
                WorkingDirectory = GetWorkingDirectory(launcherPath),
                TrackingPath = null,
                TrackInstallDirectory = false
            };
        }

        private static string GetWorkingDirectory(string launcherPath)
        {
            if (string.IsNullOrWhiteSpace(launcherPath))
            {
                return string.Empty;
            }

            var slash = Math.Max(launcherPath.LastIndexOf('\\'), launcherPath.LastIndexOf('/'));
            return slash > 0 ? launcherPath.Substring(0, slash) : string.Empty;
        }
    }
}
