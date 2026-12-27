using Playnite.SDK;
using Playnite.SDK.Models;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RecompLauncherLibrary
{
    /// <summary>
    /// One-time application of catalog metadata to RecompLauncher games already in the Playnite database.
    /// </summary>
    internal sealed class CatalogMigration
    {
        private static readonly ILogger logger = LogManager.GetLogger();

        private readonly RecompLauncherLibraryPlugin plugin;

        public CatalogMigration(RecompLauncherLibraryPlugin plugin)
        {
            this.plugin = plugin;
        }

        public void Run()
        {
            var api = plugin.PlayniteApi;
            if (api?.Database?.Games == null)
            {
                return;
            }

            var record = new CatalogMigrationRecord(plugin.GetPluginUserDataPath());
            var pending = api.Database.Games
                .Where(g => g != null && g.PluginId == plugin.Id && !string.IsNullOrWhiteSpace(g.GameId) && !record.Contains(g.Id))
                .Select(g => g.Id)
                .ToList();
            if (pending.Count == 0)
            {
                return;
            }

            var snapshot = plugin.GetLibrarySnapshot();
            if (snapshot?.Catalog == null)
            {
                logger.Warn("RecompLauncher catalog unavailable; catalog metadata for existing games will be retried on the next library update.");
                return;
            }

            var done = new List<Guid>();
            using (api.Database.BufferedUpdate())
            {
                foreach (var id in pending)
                {
                    try
                    {
                        if (Apply(api, snapshot, id))
                        {
                            done.Add(id);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex, "Failed to apply catalog metadata to game " + id + ".");
                    }
                }
            }

            record.MarkApplied(done);
            if (done.Count > 0)
            {
                logger.Info("Applied RecompLauncher catalog metadata to " + done.Count + " existing game(s).");
            }
        }

        /// <summary>Returns true when the game is finished (updated, nothing to change, or no catalog match is possible later).</summary>
        private bool Apply(IPlayniteAPI api, ImportResult snapshot, Guid id)
        {
            var game = api.Database.Games.Get(id);
            if (game == null || game.PluginId != plugin.Id)
            {
                return false;
            }

            snapshot.LibraryGames.TryGetValue(game.GameId, out var libraryGame);
            var entry = snapshot.Catalog.Find(game.GameId, libraryGame?.Repo);
            if (entry == null)
            {
                // Not in the catalog yet: try again on a later library update.
                return false;
            }

            var planned = ExistingGameMetadata.Build(ReadState(game), entry, libraryGame);
            if (planned == null)
            {
                return true;
            }

            // Download images before touching the database, then re-read the game so edits made meanwhile are respected.
            var cover = DownloadIfNeeded(api, planned.CoverImageUrl, id);
            var background = DownloadIfNeeded(api, planned.BackgroundImageUrl, id);
            var icon = DownloadIfNeeded(api, planned.IconUrl, id);

            var current = api.Database.Games.Get(id);
            if (current == null || current.PluginId != plugin.Id)
            {
                RemoveUnused(api, cover, background, icon);
                return false;
            }

            var fresh = ExistingGameMetadata.Build(ReadState(current), entry, libraryGame);
            var updated = current;
            var changed = false;

            if (!string.IsNullOrWhiteSpace(fresh.Name) && !string.Equals(fresh.Name, updated.Name, StringComparison.Ordinal))
            {
                updated.Name = fresh.Name;
                changed = true;
            }

            if (string.IsNullOrWhiteSpace(updated.Description) && !string.IsNullOrWhiteSpace(fresh.Description))
            {
                updated.Description = fresh.Description;
                changed = true;
            }

            if (fresh.ReleaseDate.HasValue && updated.ReleaseDate == null)
            {
                updated.ReleaseDate = new ReleaseDate(fresh.ReleaseDate.Value);
                changed = true;
            }

            changed |= AssignImage(api, cover, fresh.CoverImageUrl, () => updated.CoverImage, v => updated.CoverImage = v);
            changed |= AssignImage(api, background, fresh.BackgroundImageUrl, () => updated.BackgroundImage, v => updated.BackgroundImage = v);
            changed |= AssignImage(api, icon, fresh.IconUrl, () => updated.Icon, v => updated.Icon = v);

            changed |= AssignList(fresh.Genres, updated.GenreIds, api.Database.Genres, v => updated.GenreIds = v);
            changed |= AssignList(fresh.Developers, updated.DeveloperIds, api.Database.Companies, v => updated.DeveloperIds = v);
            changed |= AssignList(fresh.Publishers, updated.PublisherIds, api.Database.Companies, v => updated.PublisherIds = v);
            if (!string.IsNullOrWhiteSpace(fresh.Series) && !HasItems(updated.SeriesIds))
            {
                updated.SeriesIds = new List<Guid> { api.Database.Series.Add(fresh.Series).Id };
                changed = true;
            }

            if (changed)
            {
                api.Database.Games.Update(updated);
            }

            return true;
        }

        private static ExistingGameState ReadState(Game game)
        {
            return new ExistingGameState
            {
                GameId = game.GameId,
                Name = game.Name,
                Description = game.Description,
                HasCover = !string.IsNullOrEmpty(game.CoverImage),
                HasBackground = !string.IsNullOrEmpty(game.BackgroundImage),
                HasIcon = !string.IsNullOrEmpty(game.Icon),
                HasGenres = HasItems(game.GenreIds),
                HasDevelopers = HasItems(game.DeveloperIds),
                HasPublishers = HasItems(game.PublisherIds),
                HasSeries = HasItems(game.SeriesIds),
                HasReleaseDate = game.ReleaseDate != null
            };
        }

        private static bool HasItems(List<Guid> ids) => ids != null && ids.Count > 0;

        private static string DownloadIfNeeded(IPlayniteAPI api, string url, Guid gameId)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            try
            {
                var dbPath = api.Database.AddFile(url, gameId);
                return string.IsNullOrEmpty(dbPath) ? null : dbPath;
            }
            catch (Exception ex)
            {
                logger.Warn(ex, "Failed to download catalog image " + url);
                return null;
            }
        }

        private static bool AssignImage(IPlayniteAPI api, string downloaded, string plannedUrl, Func<string> get, Action<string> set)
        {
            if (downloaded == null)
            {
                return false;
            }

            if (plannedUrl != null && string.IsNullOrEmpty(get()))
            {
                set(downloaded);
                return true;
            }

            TryRemove(api, downloaded);
            return false;
        }

        private static void RemoveUnused(IPlayniteAPI api, params string[] files)
        {
            foreach (var file in files)
            {
                if (file != null)
                {
                    TryRemove(api, file);
                }
            }
        }

        private static void TryRemove(IPlayniteAPI api, string dbPath)
        {
            try
            {
                api.Database.RemoveFile(dbPath);
            }
            catch (Exception ex)
            {
                logger.Warn(ex, "Failed to remove unused catalog image " + dbPath);
            }
        }

        private static bool AssignList<T>(List<string> values, List<Guid> current, IItemCollection<T> collection, Action<List<Guid>> set)
            where T : DatabaseObject
        {
            if (values == null || values.Count == 0 || HasItems(current))
            {
                return false;
            }

            set(collection.Add(values.Select(v => (MetadataProperty)new MetadataNameProperty(v))).Select(item => item.Id).ToList());
            return true;
        }
    }
}
