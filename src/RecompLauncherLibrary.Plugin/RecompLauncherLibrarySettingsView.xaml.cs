using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace RecompLauncherLibrary
{
    public partial class RecompLauncherLibrarySettingsView : UserControl
    {
        public RecompLauncherLibrarySettingsView()
        {
            InitializeComponent();
        }

        private void BrowseLauncher_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select recomplauncher.exe",
                Filter = "RecompLauncher|recomplauncher.exe|Executables|*.exe|All files|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == true)
            {
                var viewModel = DataContext as RecompLauncherLibrarySettingsViewModel;
                if (viewModel?.Settings != null)
                {
                    viewModel.Settings.LauncherPath = dialog.FileName;
                }
            }
        }

        private void BrowseLibrary_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select library.json",
                Filter = "RecompLauncher library|library.json|JSON files|*.json|All files|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == true)
            {
                var viewModel = DataContext as RecompLauncherLibrarySettingsViewModel;
                if (viewModel?.Settings != null)
                {
                    viewModel.Settings.LibraryJsonPath = dialog.FileName;
                }
            }
        }
    }
}
