using RecompLauncherLibrary.Core.Evaluation;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class GameBuildEvaluatorTests
    {
        private readonly FakeEnvironmentProvider environment =
            new FakeEnvironmentProvider("/home/player/.config", "/home/player/.local/share");

        [Fact]
        public void Evaluate_ReadyGame_IsInstalled()
        {
            var fs = new FakeFileSystem();
            fs.AddFile("/games/dkb-pc-recomp/DKB-Recomp.exe", "exe");
            fs.AddFile("/games/dkb-pc-recomp/assets/ready.flag", "ok");

            var game = new InstalledGame
            {
                Id = "dkb-pc-recomp",
                Path = "/games/dkb-pc-recomp",
                Exe = "DKB-Recomp.exe",
                PrepareDone = { "{install}/assets/ready.flag" }
            };

            var evaluation = new GameBuildEvaluator(fs, environment).Evaluate(game);
            Assert.True(evaluation.ExeExists);
            Assert.True(evaluation.IsBuilt);
            Assert.True(evaluation.IsInstalled);
        }

        [Fact]
        public void Evaluate_MissingPrepareOutput_IsNotBuilt()
        {
            var fs = new FakeFileSystem();
            fs.AddFile("/games/mkw-recomp/mkw.exe", "exe");

            var game = new InstalledGame
            {
                Id = "mkw-recomp",
                Path = "/games/mkw-recomp",
                Exe = "mkw.exe",
                PrepareDone = { "{data}/built.flag" }
            };

            var evaluation = new GameBuildEvaluator(fs, environment).Evaluate(game);
            Assert.True(evaluation.ExeExists);
            Assert.False(evaluation.IsBuilt);
            Assert.False(evaluation.IsInstalled);
        }

        [Fact]
        public void Evaluate_MissingExe_IsNotInstalled()
        {
            var fs = new FakeFileSystem();
            fs.AddDirectory("/games/longshot");

            var game = new InstalledGame
            {
                Id = "longshot",
                Path = "/games/longshot",
                Exe = "Longshot.exe"
            };

            var evaluation = new GameBuildEvaluator(fs, environment).Evaluate(game);
            Assert.False(evaluation.ExeExists);
            Assert.True(evaluation.IsBuilt);
            Assert.False(evaluation.IsInstalled);
        }

        [Fact]
        public void Evaluate_PrepareDirectoryCountsAsPresent()
        {
            var fs = new FakeFileSystem();
            fs.AddFile("/games/dkb/DKB-Recomp.exe", "exe");
            fs.AddDirectory("/games/dkb/extracted");

            var game = new InstalledGame
            {
                Path = "/games/dkb",
                Exe = "DKB-Recomp.exe",
                PrepareDone = { "{install}/extracted" }
            };

            var evaluation = new GameBuildEvaluator(fs, environment).Evaluate(game);
            Assert.True(evaluation.IsBuilt);
        }
    }
}
