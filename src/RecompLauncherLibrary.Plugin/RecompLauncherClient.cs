using Playnite.SDK;
using RecompLauncherLibrary.Core.Launch;
using System;
using System.Diagnostics;
using System.IO;

namespace RecompLauncherLibrary
{
    public class RecompLauncherClient : LibraryClient
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private readonly RecompLauncherLibraryPlugin plugin;

        public RecompLauncherClient(RecompLauncherLibraryPlugin plugin)
        {
            this.plugin = plugin ?? throw new ArgumentNullException(nameof(plugin));
        }

        public override bool IsInstalled
        {
            get
            {
                try
                {
                    var path = plugin.ResolveLauncherPath();
                    return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
                }
                catch (Exception ex)
                {
                    logger.Warn(ex, "Unable to detect RecompLauncher installation.");
                    return false;
                }
            }
        }

        public override string Icon => plugin.LibraryIcon;

        public override void Open()
        {
            RecompLauncherProcess.StartClient(plugin);
        }
    }

    internal static class RecompLauncherProcess
    {
        private static readonly ILogger logger = LogManager.GetLogger();

        public static bool StartClient(RecompLauncherLibraryPlugin plugin)
        {
            var spec = LaunchSpecBuilder.ForClient(plugin.ResolveLauncherPath(), plugin.IsFullscreenMode());
            return Start(spec);
        }

        public static bool Start(LaunchSpec spec)
        {
            if (spec == null || string.IsNullOrWhiteSpace(spec.Path) || !File.Exists(spec.Path))
            {
                logger.Error("RecompLauncher executable was not found: " + (spec?.Path ?? "(null)"));
                return false;
            }

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = spec.Path,
                    Arguments = spec.Arguments ?? string.Empty,
                    WorkingDirectory = string.IsNullOrWhiteSpace(spec.WorkingDirectory)
                        ? Path.GetDirectoryName(spec.Path)
                        : spec.WorkingDirectory,
                    UseShellExecute = true
                };
                Process.Start(startInfo);
                return true;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to start RecompLauncher.");
                return false;
            }
        }
    }
}
