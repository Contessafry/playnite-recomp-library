using System.IO;
using System.Linq;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Import;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class LibraryImporterTests
    {
        [Fact]
        public void Import_SkipsUnbuiltGamesWhenToggleEnabled()
        {
            var env = new FakeEnvironmentProvider("/appdata", "/local");
            var fs = SeedLibrary(includeReadyFlag: false);
            var importer = new LibraryImporter(fs, env, OfflineCatalog(fs));

            var result = importer.Import(new RecompLauncherLibrarySettings
            {
                LibraryJsonPath = "/appdata/com.recomplauncher.app/library.json",
                ImportOnlyBuiltGames = true
            });

            Assert.DoesNotContain(result.Games, g => g.GameId == "mkw-recomp");
            Assert.Contains(result.Games, g => g.GameId == "longshot" && g.IsInstalled);
        }

        [Fact]
        public void Import_IncludesUnbuiltGamesAsUninstalledWhenToggleDisabled()
        {
            var env = new FakeEnvironmentProvider("/appdata", "/local");
            var fs = SeedLibrary(includeReadyFlag: false);
            var importer = new LibraryImporter(fs, env, OfflineCatalog(fs));

            var result = importer.Import(new RecompLauncherLibrarySettings
            {
                LibraryJsonPath = "/appdata/com.recomplauncher.app/library.json",
                ImportOnlyBuiltGames = false
            });

            var mkw = Assert.Single(result.Games, g => g.GameId == "mkw-recomp");
            Assert.False(mkw.IsInstalled);
        }

        [Fact]
        public void Import_MissingLibrary_ReturnsEmptyWithoutThrowing()
        {
            var importer = new LibraryImporter(new FakeFileSystem(), new FakeEnvironmentProvider("/missing", "/missing"));
            var result = importer.Import(new RecompLauncherLibrarySettings());
            Assert.Empty(result.Games);
            Assert.NotEmpty(result.Warnings);
        }

        internal static CatalogLoader OfflineCatalog(FakeFileSystem fs)
        {
            return new CatalogLoader(fs, _ => throw new System.Net.Http.HttpRequestException("offline"));
        }

        private static FakeFileSystem SeedLibrary(bool includeReadyFlag)
        {
            var fs = new FakeFileSystem();
            var json = File.ReadAllText(Path.Combine(System.AppContext.BaseDirectory, "Fixtures", "library-v4.json"))
                .Replace(@"D:\\Emulation\\recomp\\dkb-pc-recomp", "/games/dkb-pc-recomp")
                .Replace(@"D:\\Emulation\\recomp\\longshot", "/games/longshot")
                .Replace(@"D:\\Emulation\\recomp\\mkw-recomp", "/games/mkw-recomp")
                .Replace("{install}/...", "{install}/assets/ready.flag");
            fs.AddFile("/appdata/com.recomplauncher.app/library.json", json);
            fs.AddFile("/games/dkb-pc-recomp/DKB-Recomp.exe", "exe");
            fs.AddFile("/games/longshot/Longshot.exe", "exe");
            fs.AddFile("/games/mkw-recomp/mkw.exe", "exe");
            if (includeReadyFlag)
            {
                fs.AddFile("/games/dkb-pc-recomp/assets/ready.flag", "ok");
                fs.AddFile("/games/mkw-recomp/recompdata/built.flag", "ok");
            }

            return fs;
        }
    }
}
