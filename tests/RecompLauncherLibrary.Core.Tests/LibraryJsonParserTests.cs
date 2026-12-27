using System.IO;
using System.Linq;
using System.Text;
using RecompLauncherLibrary.Core.IO;
using RecompLauncherLibrary.Core.Parsing;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class LibraryJsonParserTests
    {
        [Fact]
        public void Parse_Format4_ReadsRealEntries()
        {
            var json = File.ReadAllText(FixturePath("library-v4.json"));
            var result = LibraryJsonParser.Parse(json);

            Assert.True(result.Success, result.Error);
            Assert.Equal(4, result.Document.Format);
            Assert.Equal(3, result.Document.Installed.Count);

            var dkb = result.Document.Installed.Single(g => g.Id == "dkb-pc-recomp");
            Assert.Equal("Donkey Kong Bananza PC Recomp", dkb.Name);
            Assert.Equal("Lucas-blip-png/dkb-pc-recomp", dkb.Repo);
            Assert.Equal("v0.7.3", dkb.Tag);
            Assert.Equal("0.7.3", dkb.Version);
            Assert.Equal(@"D:\Emulation\recomp\dkb-pc-recomp", dkb.Path);
            Assert.Equal("DKB-Recomp.exe", dkb.Exe);
            Assert.Equal(133667604UL, dkb.Size);
            Assert.True(dkb.Verified);
            Assert.Equal(766UL, dkb.PlayedSecs);
            Assert.Equal(1798236420UL, dkb.LastPlayed);
            Assert.Equal(new[] { "{install}/..." }, dkb.PrepareDone);

            var longshot = result.Document.Installed.Single(g => g.Id == "longshot");
            Assert.Equal("Longshot.exe", longshot.Exe);

            var mkw = result.Document.Installed.Single(g => g.Id == "mkw-recomp");
            Assert.Equal("mkw.exe", mkw.Exe);
        }

        [Fact]
        public void Parse_SkipsLargeFilesArray_WithoutFailing()
        {
            var builder = new StringBuilder();
            builder.Append("{\"format\":4,\"installed\":{\"dkb-pc-recomp\":{");
            builder.Append("\"id\":\"dkb-pc-recomp\",\"name\":\"Donkey Kong Bananza PC Recomp\",");
            builder.Append("\"exe\":\"DKB-Recomp.exe\",\"path\":\"D:\\\\game\",\"files\":[");
            for (var i = 0; i < 120000; i++)
            {
                if (i > 0)
                {
                    builder.Append(',');
                }

                builder.Append("\"assets/file-").Append(i).Append(".bin\"");
            }

            builder.Append("],\"played_secs\":766}}}");
            var json = builder.ToString();
            Assert.True(Encoding.UTF8.GetByteCount(json) > 2 * 1024 * 1024);

            var result = LibraryJsonParser.Parse(json);
            Assert.True(result.Success, result.Error);
            var game = Assert.Single(result.Document.Installed);
            Assert.Equal("dkb-pc-recomp", game.Id);
            Assert.Equal(766UL, game.PlayedSecs);
            Assert.Null(game.GetType().GetProperty("Files"));
        }

        [Fact]
        public void Parse_CorruptJson_ReturnsFailure()
        {
            var result = LibraryJsonParser.Parse("{ this is not json");
            Assert.False(result.Success);
            Assert.Contains("corrupt", result.Error);
        }

        [Fact]
        public void Parse_EmptyJson_ReturnsFailure()
        {
            var result = LibraryJsonParser.Parse("   ");
            Assert.False(result.Success);
        }

        [Fact]
        public void ParseFile_MissingFile_ReturnsFailure()
        {
            var result = LibraryJsonParser.ParseFile("/tmp/does-not-exist-library.json", new PhysicalFileSystem());
            Assert.False(result.Success);
            Assert.Contains("not found", result.Error);
        }

        [Fact]
        public void ParseFile_ReadsSharedFileFromDisk()
        {
            var path = Path.Combine(Path.GetTempPath(), "recomp-library-parser-test.json");
            File.WriteAllText(path, File.ReadAllText(FixturePath("library-v4.json")));
            try
            {
                using (var lockStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    var result = LibraryJsonParser.ParseFile(path, new PhysicalFileSystem());
                    Assert.True(result.Success, result.Error);
                    Assert.Equal(3, result.Document.Installed.Count);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Parse_UsesMapKeyWhenIdMissing()
        {
            var result = LibraryJsonParser.Parse("{\"format\":4,\"installed\":{\"longshot\":{\"name\":\"Longshot\",\"exe\":\"Longshot.exe\"}}}");
            Assert.True(result.Success, result.Error);
            Assert.Equal("longshot", Assert.Single(result.Document.Installed).Id);
        }

        private static string FixturePath(string name)
        {
            return Path.Combine(System.AppContext.BaseDirectory, "Fixtures", name);
        }
    }
}
