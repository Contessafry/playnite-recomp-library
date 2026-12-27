using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;

namespace RecompLauncherLibrary
{
    public class RecompLauncherUninstallController : UninstallController
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private readonly RecompLauncherLibraryPlugin plugin;

        public RecompLauncherUninstallController(Game game, RecompLauncherLibraryPlugin plugin) : base(game)
        {
            this.plugin = plugin;
            Name = "Uninstall using RecompLauncher";
        }

        public override void Uninstall(UninstallActionArgs args)
        {
            try
            {
                RecompLauncherProcess.StartClient(plugin);
            }
            catch (System.Exception ex)
            {
                logger.Error(ex, "Failed to open RecompLauncher for uninstallation.");
            }

            // The SDK only exposes Uninstalled. The next library update re-imports the title if it is still present.
            InvokeOnUninstalled(new GameUninstalledEventArgs());
        }
    }
}
