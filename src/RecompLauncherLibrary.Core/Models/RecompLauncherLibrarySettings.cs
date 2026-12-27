using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RecompLauncherLibrary.Core.Models
{
    /// <summary>
    /// User-facing plugin settings. Empty paths mean auto-detect RecompLauncher defaults.
    /// </summary>
    public sealed class RecompLauncherLibrarySettings : INotifyPropertyChanged
    {
        private string launcherPath = string.Empty;
        private string libraryJsonPath = string.Empty;
        private bool importOnlyBuiltGames = true;
        private bool syncPlaytime = true;
        private bool useCleanNames = true;

        public event PropertyChangedEventHandler PropertyChanged;

        public string LauncherPath
        {
            get => launcherPath;
            set => SetField(ref launcherPath, value ?? string.Empty);
        }

        public string LibraryJsonPath
        {
            get => libraryJsonPath;
            set => SetField(ref libraryJsonPath, value ?? string.Empty);
        }

        public bool ImportOnlyBuiltGames
        {
            get => importOnlyBuiltGames;
            set => SetField(ref importOnlyBuiltGames, value);
        }

        public bool SyncPlaytime
        {
            get => syncPlaytime;
            set => SetField(ref syncPlaytime, value);
        }

        public bool UseCleanNames
        {
            get => useCleanNames;
            set => SetField(ref useCleanNames, value);
        }

        public RecompLauncherLibrarySettings Clone()
        {
            return new RecompLauncherLibrarySettings
            {
                LauncherPath = LauncherPath,
                LibraryJsonPath = LibraryJsonPath,
                ImportOnlyBuiltGames = ImportOnlyBuiltGames,
                SyncPlaytime = SyncPlaytime,
                UseCleanNames = UseCleanNames
            };
        }

        private void SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
