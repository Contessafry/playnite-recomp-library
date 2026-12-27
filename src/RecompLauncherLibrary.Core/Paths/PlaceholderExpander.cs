using System;
using System.IO;
using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.Paths
{
    /// <summary>
    /// Expands RecompLauncher prepare-path placeholders.
    /// </summary>
    public static class PlaceholderExpander
    {
        public static string Expand(string value, string installPath, IEnvironmentProvider environment)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value ?? string.Empty;
            }

            var install = installPath ?? string.Empty;
            var data = string.IsNullOrEmpty(install)
                ? "recompdata"
                : Path.Combine(install, "recompdata");
            var config = environment != null ? environment.GetApplicationDataDirectory() ?? string.Empty : string.Empty;
            var local = environment != null ? environment.GetLocalApplicationDataDirectory() ?? string.Empty : string.Empty;

            var expanded = ReplaceIgnoreCase(value, "{install}", install);
            expanded = ReplaceIgnoreCase(expanded, "{data}", data);
            expanded = ReplaceIgnoreCase(expanded, "{config}", config);
            expanded = ReplaceIgnoreCase(expanded, "{local}", local);
            return expanded;
        }

        private static string ReplaceIgnoreCase(string value, string token, string replacement)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(token))
            {
                return value;
            }

            var result = value;
            var start = 0;
            while (start < result.Length)
            {
                var index = result.IndexOf(token, start, StringComparison.OrdinalIgnoreCase);
                if (index < 0)
                {
                    break;
                }

                var insert = replacement ?? string.Empty;
                result = result.Substring(0, index) + insert + result.Substring(index + token.Length);
                start = index + insert.Length;
            }

            return result;
        }
    }
}
