using System;
using System.Text.RegularExpressions;
using RecompLauncherLibrary.Core.Models;

namespace RecompLauncherLibrary.Core.Metadata
{
    public static class RepositoryLinkBuilder
    {
        private static readonly Regex OwnerRepoPattern = new Regex(
            @"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$",
            RegexOptions.CultureInvariant | RegexOptions.Compiled);

        public static ImportedLink TryCreate(string repo)
        {
            if (string.IsNullOrWhiteSpace(repo))
            {
                return null;
            }

            var value = repo.Trim();
            if (value.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                return new ImportedLink("Repository", value);
            }

            if (OwnerRepoPattern.IsMatch(value))
            {
                return new ImportedLink("Repository", "https://github.com/" + value);
            }

            return null;
        }
    }
}
