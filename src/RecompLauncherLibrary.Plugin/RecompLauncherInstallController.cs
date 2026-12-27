using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;

namespace RecompLauncherLibrary
{
    public class RecompLauncherInstallController : InstallController
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private readonly RecompLauncherLibraryPlugin plugin;

        public RecompLauncherInstallController(Game game, RecompLauncherLibraryPlugin plugin) : base(game)
        {
            this.plugin = plugin;
            Name = "Install using RecompLauncher";
        }

        public override void Install(InstallActionArgs args)
        {
            try
            {
                RecompLauncherProcess.StartClient(plugin);
            }
            catch (System.Exception ex)
            {
                logger.Error(ex, "Failed to open RecompLauncher for installation.");
            }

            // RecompLauncher owns install/setup. Playnite stays uninstalled until the next library update.
            InvokeOnInstallationCancelled(new GameInstallationCancelledEventArgs());
        }
    }
}
