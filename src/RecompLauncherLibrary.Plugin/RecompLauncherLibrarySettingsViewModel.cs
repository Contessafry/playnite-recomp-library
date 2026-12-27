using Playnite.SDK;
using RecompLauncherLibrary.Core.IO;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Paths;
using System.Collections.Generic;

namespace RecompLauncherLibrary
{
    public class RecompLauncherLibrarySettingsViewModel : ObservableObject, ISettings
    {
        private readonly RecompLauncherLibraryPlugin plugin;
        private readonly PhysicalFileSystem fileSystem = new PhysicalFileSystem();
        private readonly SystemEnvironmentProvider environment = new SystemEnvironmentProvider();
        private RecompLauncherLibrarySettings editingClone;
        private RecompLauncherLibrarySettings settings;

        public RecompLauncherLibrarySettings Settings
        {
            get => settings;
            set
            {
                settings = value;
                OnPropertyChanged();
            }
        }

        public RecompLauncherLibrarySettingsViewModel(RecompLauncherLibraryPlugin plugin)
        {
            this.plugin = plugin;
            var saved = plugin.LoadPluginSettings<RecompLauncherLibrarySettings>();
            Settings = saved ?? new RecompLauncherLibrarySettings();
        }

        public void BeginEdit()
        {
            editingClone = Settings.Clone();
        }

        public void CancelEdit()
        {
            if (editingClone != null)
            {
                Settings = editingClone;
            }
        }

        public void EndEdit()
        {
            plugin.SavePluginSettings(Settings);
        }

        public bool VerifySettings(out List<string> errors)
        {
            errors = new List<string>();
            if (!string.IsNullOrWhiteSpace(Settings.LauncherPath) && !fileSystem.FileExists(Settings.LauncherPath.Trim()))
            {
                errors.Add("The selected recomplauncher.exe path does not exist.");
            }

            if (!string.IsNullOrWhiteSpace(Settings.LibraryJsonPath) && !fileSystem.FileExists(Settings.LibraryJsonPath.Trim()))
            {
                errors.Add("The selected library.json path does not exist.");
            }

            return errors.Count == 0;
        }

        public string DetectedLauncherPath => DefaultPaths.GetDefaultLauncherPath(environment);

        public string DetectedLibraryJsonPath => DefaultPaths.GetDefaultLibraryJsonPath(environment);

        public bool DetectedLauncherExists => fileSystem.FileExists(
            string.IsNullOrWhiteSpace(Settings.LauncherPath) ? DetectedLauncherPath : Settings.LauncherPath);

        public bool DetectedLibraryExists => fileSystem.FileExists(
            string.IsNullOrWhiteSpace(Settings.LibraryJsonPath) ? DetectedLibraryJsonPath : Settings.LibraryJsonPath);
    }
}
