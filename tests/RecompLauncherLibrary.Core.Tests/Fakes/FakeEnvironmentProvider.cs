using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.Tests.Fakes
{
    internal sealed class FakeEnvironmentProvider : IEnvironmentProvider
    {
        public FakeEnvironmentProvider(string appData, string localAppData)
        {
            AppData = appData;
            LocalAppData = localAppData;
        }

        public string AppData { get; }

        public string LocalAppData { get; }

        public string GetApplicationDataDirectory() => AppData;

        public string GetLocalApplicationDataDirectory() => LocalAppData;
    }
}
