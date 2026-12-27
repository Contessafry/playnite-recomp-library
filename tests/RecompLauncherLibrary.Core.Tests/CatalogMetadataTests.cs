using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Import;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class CatalogMetadataTests
    {
        private const string DataDir = "/appdata/com.recomplauncher.app";
        private const string LibraryPath = DataDir + "/library.json";
        private const string CachePath = DataDir + "/cache/pc-catalog.json";

        private static byte[] SampleCatalog()
        {
            return File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "pc-catalog-sample.json"));
        }

        private static FakeFileSystem Library()
        {
            var fs = new FakeFileSystem();
            fs.AddFile(LibraryPath, @"{
  ""format"": 4,
  ""installed"": {
    ""recompia"": { ""id"": ""recompia"", ""name"": ""Recompia"", ""repo"": ""Dittobyte/Recompia"", ""path"": ""/games/recompia"", ""exe"": ""Recompia.exe"" },
    ""mkw-local-id"": { ""id"": ""mkw-local-id"", ""name"": ""Mario Kart Wii (PC Recomp)"", ""repo"": ""https://github.com/AdriaDam10/mkw-recomp.git"", ""path"": ""/games/mkw"", ""exe"": ""mkw.exe"" },
    ""dkb-pc-recomp"": { ""id"": ""dkb-pc-recomp"", ""name"": ""Donkey Kong Bananza PC Recomp"", ""repo"": ""Lucas-blip-png/dkb-pc-recomp"", ""path"": ""/games/dkb"", ""exe"": ""DKB-Recomp.exe"" },
    ""longshot"": { ""id"": ""longshot"", ""name"": ""Longshot"", ""repo"": ""example/longshot"", ""path"": ""/games/longshot"", ""exe"": ""Longshot.exe"" },
    ""pokopia-recomp-2"": { ""id"": ""pokopia-recomp-2"", ""name"": ""Pokopia Recomp"", ""repo"": ""someone/else"", ""path"": ""/games/p"", ""exe"": ""p.exe"" },
    ""jak-fork"": { ""id"": ""jak-fork"", ""name"": ""Jak Fork"", ""repo"": ""open-goal/jak-project"", ""path"": ""/games/j"", ""exe"": ""j.exe"" }
  }
}");
            return fs;
        }

        private static ImportResult Import(FakeFileSystem fs, Func<string, byte[]> download)
        {
            var importer = new LibraryImporter(fs, new FakeEnvironmentProvider("/appdata", "/local"), new CatalogLoader(fs, download));
            return importer.Import(new RecompLauncherLibrarySettings { LibraryJsonPath = LibraryPath, ImportOnlyBuiltGames = false });
        }

        [Fact]
        public void OnlineCatalog_AppliesOriginalNameAndMetadata()
        {
            string requested = null;
            var result = Import(Library(), url => { requested = url; return SampleCatalog(); });

            Assert.Equal(CatalogLoader.CatalogUrl, requested);
            var game = Assert.Single(result.Games, g => g.GameId == "recompia");
            Assert.Equal("Pokemon Pokopia", game.Name);
            Assert.Equal("A cozy life-simulation.", game.Description);
            Assert.Equal("https://recompstore.com/media/recompia-cover.jpg", game.CoverImageUrl);
            Assert.Equal("https://recompstore.com/media/recompia-hero.jpg", game.BackgroundImageUrl);
            Assert.Equal("https://recompstore.com/media/recompia-icon.png", game.IconUrl);
        }

        [Fact]
        public void OnlineCatalog_AppliesAboutFields()
        {
            var result = Import(Library(), _ => SampleCatalog());
            var mkw = Assert.Single(result.Games, g => g.GameId == "mkw-local-id");
            Assert.Equal(new[] { "Racing", "Adventure" }, mkw.Genres);
            Assert.Equal(new[] { "Nintendo EPD Production Group No. 9" }, mkw.Developers);
            Assert.Equal(new[] { "Nintendo", "Gradiente" }, mkw.Publishers);
            Assert.Equal("Mario Kart", mkw.Series);
            Assert.Equal(new DateTime(2025, 6, 5), mkw.ReleaseDate);
        }

        [Fact]
        public void MatchesByRepo_WhenIdDiffers_AndRepoIsUrl()
        {
            var result = Import(Library(), _ => SampleCatalog());
            var mkw = Assert.Single(result.Games, g => g.GameId == "mkw-local-id");
            Assert.Equal("Mario Kart World", mkw.Name);
        }

        [Fact]
        public void MatchesReplacedId()
        {
            var result = Import(Library(), _ => SampleCatalog());
            Assert.Equal("Pokemon Pokopia", Assert.Single(result.Games, g => g.GameId == "pokopia-recomp-2").Name);
        }

        [Fact]
        public void AmbiguousRepo_IsNotMatched()
        {
            var result = Import(Library(), _ => SampleCatalog());
            Assert.Equal("Jak Fork", Assert.Single(result.Games, g => g.GameId == "jak-fork").Name);
        }

        [Fact]
        public void MissingFields_AreLeftEmpty_AndLibraryNameKept()
        {
            var result = Import(Library(), _ => SampleCatalog());

            var dkb = Assert.Single(result.Games, g => g.GameId == "dkb-pc-recomp");
            Assert.Equal("Donkey Kong Bananza", dkb.Name);
            Assert.Null(dkb.Description);
            Assert.Null(dkb.CoverImageUrl);
            Assert.Null(dkb.BackgroundImageUrl);
            Assert.Null(dkb.IconUrl);
            Assert.Empty(dkb.Genres);
            Assert.Empty(dkb.Developers);
            Assert.Empty(dkb.Publishers);
            Assert.Null(dkb.Series);
            Assert.Null(dkb.ReleaseDate);

            var recompia = Assert.Single(result.Games, g => g.GameId == "recompia");
            Assert.Empty(recompia.Genres);
            Assert.Null(recompia.ReleaseDate);

            var mkw = Assert.Single(result.Games, g => g.GameId == "mkw-local-id");
            Assert.Null(mkw.Description);
            Assert.Null(mkw.BackgroundImageUrl);

            var longshot = Assert.Single(result.Games, g => g.GameId == "longshot");
            Assert.Equal("Longshot", longshot.Name);
            Assert.Null(longshot.CoverImageUrl);
        }

        [Fact]
        public void OnlineFailure_FallsBackToLocalCache()
        {
            var fs = Library();
            fs.AddFile(CachePath, SampleCatalog());
            var result = Import(fs, _ => throw new HttpRequestException("offline"));

            Assert.Equal("Pokemon Pokopia", Assert.Single(result.Games, g => g.GameId == "recompia").Name);
            Assert.Contains(result.Warnings, w => w.Contains("local cache"));
        }

        [Fact]
        public void InvalidOnlineCatalog_FallsBackToLocalCache()
        {
            var fs = Library();
            fs.AddFile(CachePath, SampleCatalog());
            var result = Import(fs, _ => Encoding.UTF8.GetBytes("<html>blocked</html>"));

            Assert.Equal("Pokemon Pokopia", Assert.Single(result.Games, g => g.GameId == "recompia").Name);
        }

        [Fact]
        public void OnlineAndCacheUnavailable_ImportsWithoutCatalogMetadata()
        {
            var result = Import(Library(), _ => throw new HttpRequestException("offline"));

            Assert.Equal(6, result.Games.Count);
            Assert.Equal("Recompia", Assert.Single(result.Games, g => g.GameId == "recompia").Name);
            Assert.Null(result.Catalog);
            Assert.Contains(result.Warnings, w => w.Contains("no local cache"));
        }

        [Fact]
        public void ExistingGame_KeepsManualEdits_AndFillsOnlyEmptyFields()
        {
            var index = CatalogParser.Parse(SampleCatalog());
            var entry = index.Find("mkw-recomp", null);
            var libraryGame = new InstalledGame { Id = "mkw-recomp", Name = "MKW Recomp" };

            var existing = new ExistingGameState
            {
                GameId = "mkw-recomp",
                Name = "My Kart Name",
                Description = "My description",
                HasCover = true,
                HasGenres = true
            };

            var merged = ExistingGameMetadata.Build(existing, entry, libraryGame);
            Assert.Null(merged.Name);
            Assert.Null(merged.Description);
            Assert.Null(merged.CoverImageUrl);
            Assert.Empty(merged.Genres);
            Assert.Equal("https://recompstore.com/media/mkw-icon.png", merged.IconUrl);
            Assert.Equal(new[] { "Nintendo" , "Gradiente" }, merged.Publishers);
            Assert.Equal("Mario Kart", merged.Series);
            Assert.Equal(new DateTime(2025, 6, 5), merged.ReleaseDate);
        }

        [Theory]
        [InlineData("Recompia")]
        [InlineData("recompia")]
        public void ExistingGame_ReplacesNameStillImportedFromRecompLauncher(string currentName)
        {
            var index = CatalogParser.Parse(SampleCatalog());
            var merged = ExistingGameMetadata.Build(
                new ExistingGameState { GameId = "recompia", Name = currentName },
                index.Find("recompia", null),
                new InstalledGame { Id = "recompia", Name = "Recompia" });
            Assert.Equal("Pokemon Pokopia", merged.Name);
        }

        [Fact]
        public void ExistingGame_KeepsCleanedImportedName_Replaceable()
        {
            var index = CatalogParser.Parse(SampleCatalog());
            var merged = ExistingGameMetadata.Build(
                new ExistingGameState { GameId = "x", Name = "Donkey Kong Bananza" },
                index.Find("recompia", null),
                new InstalledGame { Id = "dkb-pc-recomp", Name = "Donkey Kong Bananza PC Recomp" });
            Assert.Equal("Pokemon Pokopia", merged.Name);
        }

        [Fact]
        public void ExistingGame_WithoutLibraryEntry_KeepsCurrentName()
        {
            var index = CatalogParser.Parse(SampleCatalog());
            var merged = ExistingGameMetadata.Build(
                new ExistingGameState { GameId = "recompia", Name = "Recompia" },
                index.Find("recompia", null),
                null);
            Assert.Null(merged.Name);
        }

        [Fact]
        public void RealCatalog_WhenPresent_ParsesRecompia()
        {
            var path = Environment.GetEnvironmentVariable("RECOMP_CATALOG_PATH");
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return;
            }

            var index = CatalogParser.Parse(File.ReadAllBytes(path));
            Assert.True(index.Count > 1000);
            var recompia = index.Find("recompia", null);
            Assert.NotNull(recompia);
            Assert.Equal("Pokemon Pokopia", recompia.Game);
            Assert.Equal(recompia, index.Find("some-other-id", "Dittobyte/Recompia"));
        }
    }
}
