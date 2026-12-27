using RecompLauncherLibrary.Core.Launch;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class LaunchArgumentsTests
    {
        [Fact]
        public void ForPlay_UsesGameId()
        {
            Assert.Equal("--play dkb-pc-recomp", LaunchArguments.ForPlay("dkb-pc-recomp"));
            Assert.Equal("--play longshot", LaunchArguments.ForPlay("longshot"));
            Assert.Equal("--play mkw-recomp", LaunchArguments.ForPlay("mkw-recomp"));
        }

        [Fact]
        public void ForPlay_QuotesIdsThatNeedIt()
        {
            Assert.Equal("--play \"game id\"", LaunchArguments.ForPlay("game id"));
        }

        [Fact]
        public void ForClient_UsesBigPictureOnlyInFullscreen()
        {
            Assert.Equal("--bigpicture", LaunchArguments.ForClient(true));
            Assert.Equal(string.Empty, LaunchArguments.ForClient(false));
        }

        [Fact]
        public void PlaySpec_TracksInstallDirectory()
        {
            var spec = LaunchSpecBuilder.ForPlay(
                @"C:\Users\Player\AppData\Local\RecompLauncher\recomplauncher.exe",
                "dkb-pc-recomp",
                @"D:\Emulation\recomp\dkb-pc-recomp");

            Assert.Equal("--play dkb-pc-recomp", spec.Arguments);
            Assert.True(spec.TrackInstallDirectory);
            Assert.Equal(@"D:\Emulation\recomp\dkb-pc-recomp", spec.TrackingPath);
            Assert.Equal(@"C:\Users\Player\AppData\Local\RecompLauncher", spec.WorkingDirectory);
        }

        [Fact]
        public void ClientSpec_MatchesInstallAndUninstallLaunch()
        {
            var fullscreen = LaunchSpecBuilder.ForClient(@"C:\RecompLauncher\recomplauncher.exe", true);
            var desktop = LaunchSpecBuilder.ForClient(@"C:\RecompLauncher\recomplauncher.exe", false);

            Assert.Equal("--bigpicture", fullscreen.Arguments);
            Assert.Equal(string.Empty, desktop.Arguments);
            Assert.False(fullscreen.TrackInstallDirectory);
        }
    }
}
