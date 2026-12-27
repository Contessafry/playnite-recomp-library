using System;
using System.Collections.Generic;

namespace RecompLauncherLibrary.Core.Catalog
{
    /// <summary>
    /// Catalog entries indexed for matching library games by id, then by repo.
    /// </summary>
    public sealed class CatalogIndex
    {
        private readonly Dictionary<string, CatalogEntry> byId = new Dictionary<string, CatalogEntry>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<CatalogEntry>> byRepo = new Dictionary<string, List<CatalogEntry>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> replaced;

        public CatalogIndex(IEnumerable<CatalogEntry> entries, Dictionary<string, string> replacedIds = null)
        {
            replaced = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (replacedIds != null)
            {
                foreach (var pair in replacedIds)
                {
                    if (!string.IsNullOrWhiteSpace(pair.Key) && !string.IsNullOrWhiteSpace(pair.Value))
                    {
                        replaced[pair.Key.Trim()] = pair.Value.Trim();
                    }
                }
            }

            foreach (var entry in entries ?? new CatalogEntry[0])
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.Id))
                {
                    continue;
                }

                byId[entry.Id.Trim()] = entry;
                var repo = NormalizeRepo(entry.Repo);
                if (repo == null)
                {
                    continue;
                }

                if (!byRepo.TryGetValue(repo, out var list))
                {
                    list = new List<CatalogEntry>();
                    byRepo[repo] = list;
                }

                list.Add(entry);
            }
        }

        public int Count => byId.Count;

        /// <summary>
        /// Matches by id (following the catalog's <c>replaced</c> ids), otherwise by repo when the repo
        /// identifies exactly one catalog entry.
        /// </summary>
        public CatalogEntry Find(string id, string repo)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                var key = id.Trim();
                if (byId.TryGetValue(key, out var direct))
                {
                    return direct;
                }

                if (replaced.TryGetValue(key, out var replacement) && byId.TryGetValue(replacement, out var moved))
                {
                    return moved;
                }
            }

            var normalized = NormalizeRepo(repo);
            if (normalized != null && byRepo.TryGetValue(normalized, out var candidates) && candidates.Count == 1)
            {
                return candidates[0];
            }

            return null;
        }

        /// <summary>
        /// Reduces "owner/repo", a GitHub/GitLab URL, or a trailing ".git" to a lowercase "owner/repo".
        /// </summary>
        public static string NormalizeRepo(string repo)
        {
            if (string.IsNullOrWhiteSpace(repo))
            {
                return null;
            }

            var value = repo.Trim().TrimEnd('/');
            if (value.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            {
                value = value.Substring(0, value.Length - 4);
            }

            var scheme = value.IndexOf("://", StringComparison.Ordinal);
            if (scheme >= 0)
            {
                var pathStart = value.IndexOf('/', scheme + 3);
                if (pathStart < 0)
                {
                    return null;
                }

                value = value.Substring(pathStart + 1);
            }

            var parts = value.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                return null;
            }

            return (parts[parts.Length - 2] + "/" + parts[parts.Length - 1]).ToLowerInvariant();
        }
    }
}
