using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace RecompLauncherLibrary.Core.Catalog
{
    /// <summary>
    /// Remembers which Playnite games already received the automatic catalog migration, so it runs
    /// once per game and never refills a field the user later changes or clears.
    /// Stored as a JSON array of Playnite game ids in the plugin's own data folder.
    /// </summary>
    public sealed class CatalogMigrationRecord
    {
        public const string FileName = "catalog-metadata-applied.json";

        private readonly string path;
        private readonly HashSet<Guid> applied = new HashSet<Guid>();

        public CatalogMigrationRecord(string pluginUserDataPath)
        {
            path = Path.Combine(pluginUserDataPath ?? string.Empty, FileName);
            Load();
        }

        public bool Contains(Guid gameId) => applied.Contains(gameId);

        public void MarkApplied(IEnumerable<Guid> gameIds)
        {
            var changed = false;
            foreach (var id in gameIds ?? Enumerable.Empty<Guid>())
            {
                changed |= applied.Add(id);
            }

            if (!changed)
            {
                return;
            }

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(applied.Select(id => id.ToString()).OrderBy(s => s, StringComparer.Ordinal).ToList());
            var temp = path + ".tmp";
            File.WriteAllText(temp, json, new UTF8Encoding(false));
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.Move(temp, path);
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(path))
                {
                    return;
                }

                var ids = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(path));
                foreach (var id in ids ?? new List<string>())
                {
                    if (Guid.TryParse(id, out var guid))
                    {
                        applied.Add(guid);
                    }
                }
            }
            catch (Exception)
            {
                // An unreadable record only means games are checked again; existing values are still never overwritten.
            }
        }
    }
}
