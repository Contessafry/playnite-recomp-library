using RecompLauncherLibrary.Core.Naming;
using Xunit;

namespace RecompLauncherLibrary.Core.Tests
{
    public class GameNameCleanerTests
    {
        [Theory]
        [InlineData("Donkey Kong Bananza PC Recomp", "Donkey Kong Bananza")]
        [InlineData("Donkey Kong Bananza - PC Recomp", "Donkey Kong Bananza")]
        [InlineData("Donkey Kong Bananza (PC Recomp)", "Donkey Kong Bananza")]
        [InlineData("Mario Kart Wii Recomp", "Mario Kart Wii")]
        [InlineData("Longshot", "Longshot")]
        [InlineData("PC Building Simulator", "PC Building Simulator")]
        [InlineData("Recomp", "Recomp")]
        public void Clean_StripsPackagingSuffixes(string input, string expected)
        {
            Assert.Equal(expected, GameNameCleaner.Clean(input));
        }
    }
}
