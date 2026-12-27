using System;
using RecompLauncherLibrary.Core.Metadata;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class GameMetadataBuilderTests
    {
        [Fact]
        public void Build_MapsPlayniteFieldsFromRealEntry()
        {
            var fs = new FakeFileSystem();
            fs.AddFile("/data/covers/dkb-pc-recomp.png", "png");

            var game = new InstalledGame
            {
                Id = "dkb-pc-recomp",
                Name = "Donkey Kong Bananza PC Recomp",
                Repo = "Lucas-blip-png/dkb-pc-recomp",
                Tag = "v0.7.3",
                Version = "0.7.3",
                Path = @"D:\Emulation\recomp\dkb-pc-recomp",
                Size = 133667604,
                PlayedSecs = 766,
                LastPlayed = 1798236420
            };

            var imported = new GameMetadataBuilder(fs).Build(
                game,
                new BuildEvaluation { ExeExists = true, IsBuilt = true },
                new RecompLauncherLibrarySettings(),
                "/data/covers");

            Assert.Equal("dkb-pc-recomp", imported.GameId);
            Assert.Equal("Donkey Kong Bananza", imported.Name);
            Assert.True(imported.IsInstalled);
            Assert.Equal(@"D:\Emulation\recomp\dkb-pc-recomp", imported.InstallDirectory);
            Assert.Equal(133667604UL, imported.InstallSize);
            Assert.Equal(766UL, imported.Playtime);
            Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798236420).LocalDateTime, imported.LastActivity);
            Assert.Equal("0.7.3", imported.Version);
            Assert.Equal("RecompLauncher", imported.Source);
            Assert.Equal("pc_windows", imported.PlatformSpecId);
            Assert.Equal("https://github.com/Lucas-blip-png/dkb-pc-recomp", Assert.Single(imported.Links).Url);
            Assert.Equal("/data/covers/dkb-pc-recomp.png", imported.CoverImagePath);
        }

        [Fact]
        public void Build_UsesTagWhenVersionMissing_AndKeepsRawNameWhenDisabled()
        {
            var imported = new GameMetadataBuilder(new FakeFileSystem()).Build(
                new InstalledGame
                {
                    Id = "longshot",
                    Name = "Longshot PC Recomp",
                    Tag = "v1.2.0",
                    Version = " ",
                    Repo = "https://gitlab.example/games/longshot"
                },
                new BuildEvaluation { ExeExists = false, IsBuilt = false },
                new RecompLauncherLibrarySettings { UseCleanNames = false, SyncPlaytime = false },
                "/covers");

            Assert.Equal("Longshot PC Recomp", imported.Name);
            Assert.Equal("v1.2.0", imported.Version);
            Assert.Equal("https://gitlab.example/games/longshot", Assert.Single(imported.Links).Url);
            Assert.Equal(0UL, imported.Playtime);
            Assert.Null(imported.LastActivity);
            Assert.False(imported.IsInstalled);
        }

        [Fact]
        public void Build_FindsJpegAndWebpCovers()
        {
            var fs = new FakeFileSystem();
            fs.AddFile("/covers/mkw-recomp.webp", "img");

            var imported = new GameMetadataBuilder(fs).Build(
                new InstalledGame { Id = "mkw-recomp", Name = "Mario Kart Wii" },
                new BuildEvaluation(),
                new RecompLauncherLibrarySettings(),
                "/covers");

            Assert.Equal("/covers/mkw-recomp.webp", imported.CoverImagePath);
        }
    }
}
