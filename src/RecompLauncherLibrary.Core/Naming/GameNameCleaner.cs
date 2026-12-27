using System;
using System.Text.RegularExpressions;

namespace RecompLauncherLibrary.Core.Naming
{
    /// <summary>
    /// Strips RecompLauncher packaging suffixes so metadata providers can match official titles.
    /// </summary>
    public static class GameNameCleaner
    {
        private static readonly Regex SuffixPattern = new Regex(
            @"\s*(?:[-\u2013\u2014]\s*)?(?:\(\s*PC\s+Recomp\s*\)|PC\s+Recomp|Recomp)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

        public static string Clean(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return name ?? string.Empty;
            }

            var trimmed = name.Trim();
            var cleaned = SuffixPattern.Replace(trimmed, string.Empty).Trim();
            cleaned = cleaned.TrimEnd('-', '\u2013', '\u2014', '(', ' ');
            if (string.IsNullOrWhiteSpace(cleaned))
            {
                return trimmed;
            }

            return cleaned;
        }
    }
}
