using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Paths;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class DefaultPathsTests
    {
        [Fact]
        public void Resolve_UsesCustomPathsWhenProvided()
        {
            var env = new FakeEnvironmentProvider("/appdata", "/local");
            var settings = new RecompLauncherLibrarySettings
            {
                LauncherPath = @"E:\Tools\recomplauncher.exe",
                LibraryJsonPath = @"E:\Data\library.json"
            };

            Assert.Equal(@"E:\Tools\recomplauncher.exe", DefaultPaths.ResolveLauncherPath(settings, env));
            Assert.Equal(@"E:\Data\library.json", DefaultPaths.ResolveLibraryJsonPath(settings, env));
        }

        [Fact]
        public void Resolve_UsesDefaultsWhenBlank()
        {
            var env = new FakeEnvironmentProvider("/appdata", "/local");
            var settings = new RecompLauncherLibrarySettings();

            Assert.EndsWith("recomplauncher.exe", DefaultPaths.ResolveLauncherPath(settings, env));
            Assert.Contains("RecompLauncher", DefaultPaths.ResolveLauncherPath(settings, env));
            Assert.EndsWith("library.json", DefaultPaths.ResolveLibraryJsonPath(settings, env));
            Assert.Contains("com.recomplauncher.app", DefaultPaths.ResolveLibraryJsonPath(settings, env));
        }
    }
}
