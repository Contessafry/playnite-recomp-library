using System;
using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.IO
{
    public sealed class SystemEnvironmentProvider : IEnvironmentProvider
    {
        public string GetApplicationDataDirectory()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) ?? string.Empty;
        }

        public string GetLocalApplicationDataDirectory()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) ?? string.Empty;
        }
    }
}
