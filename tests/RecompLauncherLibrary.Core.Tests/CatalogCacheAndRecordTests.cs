using System;
using System.IO;
using System.Net.Http;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Tests.Fakes;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class CatalogCacheAndRecordTests
    {
        private static byte[] SampleCatalog()
        {
            return File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "pc-catalog-sample.json"));
        }

        [Fact]
        public void MemoryCache_ReusesCatalogWithinDuration_AndReloadsAfter()
        {
            var calls = 0;
            var now = new DateTime(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc);
            var loader = new CatalogLoader(new FakeFileSystem(), _ => { calls++; return SampleCatalog(); }, TimeSpan.FromMinutes(10), () => now);

            var first = loader.Load(null);
            var second = loader.Load(null);
            Assert.Equal(1, calls);
            Assert.Same(first.Index, second.Index);

            now = now.AddMinutes(11);
            loader.Load(null);
            Assert.Equal(2, calls);
        }

        [Fact]
        public void MemoryCache_DoesNotCacheFailures()
        {
            var calls = 0;
            var loader = new CatalogLoader(new FakeFileSystem(), _ => { calls++; throw new HttpRequestException("offline"); });
            Assert.Null(loader.Load(null).Index);
            Assert.Null(loader.Load(null).Index);
            Assert.Equal(2, calls);
        }

        [Fact]
        public void MigrationRecord_PersistsAppliedGames()
        {
            var dir = Path.Combine(Path.GetTempPath(), "recomp-record-" + Guid.NewGuid().ToString("N"));
            try
            {
                var a = Guid.NewGuid();
                var b = Guid.NewGuid();
                var record = new CatalogMigrationRecord(dir);
                Assert.False(record.Contains(a));
                record.MarkApplied(new[] { a });

                var reloaded = new CatalogMigrationRecord(dir);
                Assert.True(reloaded.Contains(a));
                Assert.False(reloaded.Contains(b));
            }
            finally
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
            }
        }

        [Fact]
        public void MigrationRecord_UnreadableFile_IsTreatedAsEmpty()
        {
            var dir = Path.Combine(Path.GetTempPath(), "recomp-record-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                File.WriteAllText(Path.Combine(dir, CatalogMigrationRecord.FileName), "not json");
                var record = new CatalogMigrationRecord(dir);
                Assert.False(record.Contains(Guid.NewGuid()));
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
