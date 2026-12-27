using RecompLauncherLibrary.Core.Paths;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class PlaceholderExpanderTests
    {
        private readonly FakeEnvironmentProvider environment =
            new FakeEnvironmentProvider(@"C:\Users\Player\AppData\Roaming", @"C:\Users\Player\AppData\Local");

        [Fact]
        public void Expand_InstallPlaceholder()
        {
            var expanded = PlaceholderExpander.Expand("{install}/assets/ready.flag", @"D:\Emulation\recomp\dkb-pc-recomp", environment);
            Assert.Equal(@"D:\Emulation\recomp\dkb-pc-recomp/assets/ready.flag", expanded);
        }

        [Fact]
        public void Expand_DataPlaceholder()
        {
            var expanded = PlaceholderExpander.Expand("{data}/built.flag", @"D:\Emulation\recomp\mkw-recomp", environment);
            Assert.Contains("recompdata", expanded);
            Assert.EndsWith("built.flag", expanded);
        }

        [Fact]
        public void Expand_ConfigPlaceholder()
        {
            var expanded = PlaceholderExpander.Expand("{config}/com.recomplauncher.app", @"D:\game", environment);
            Assert.Equal(@"C:\Users\Player\AppData\Roaming/com.recomplauncher.app", expanded);
        }

        [Fact]
        public void Expand_LocalPlaceholder()
        {
            var expanded = PlaceholderExpander.Expand("{local}/RecompLauncher/recomplauncher.exe", @"D:\game", environment);
            Assert.Equal(@"C:\Users\Player\AppData\Local/RecompLauncher/recomplauncher.exe", expanded);
        }

        [Fact]
        public void Expand_IsCaseInsensitive()
        {
            var expanded = PlaceholderExpander.Expand("{INSTALL}/ok", @"D:\game", environment);
            Assert.Equal(@"D:\game/ok", expanded);
        }
    }
}
