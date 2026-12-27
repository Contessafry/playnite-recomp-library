using System;
using System.IO;
using System.Net.Http;
using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.Catalog
{
    public sealed class CatalogLoadResult
    {
        public CatalogIndex Index { get; set; }

        /// <summary>"online", "cache" or null when no catalog could be loaded.</summary>
        public string Source { get; set; }

        public string Warning { get; set; }
    }

    /// <summary>
    /// Loads the RecompLauncher catalog from https://recomplauncher.com/pc-catalog.json and falls back
    /// to the local copy in &lt;data dir&gt;\cache\pc-catalog.json when the download fails.
    /// </summary>
    public sealed class CatalogLoader
    {
        public const string CatalogUrl = "https://recomplauncher.com/pc-catalog.json";
        public const string CacheFolderName = "cache";
        public const string CatalogFileName = "pc-catalog.json";

        private static readonly HttpClient http = CreateClient();

        private readonly IFileSystem fileSystem;
        private readonly Func<string, byte[]> download;
        private readonly TimeSpan memoryCacheDuration;
        private readonly Func<DateTime> clock;
        private readonly object sync = new object();
        private CatalogLoadResult cached;
        private DateTime cachedAt;

        public CatalogLoader(IFileSystem fileSystem, Func<string, byte[]> download = null, TimeSpan? memoryCacheDuration = null, Func<DateTime> clock = null)
        {
            this.fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
            this.download = download ?? Download;
            this.memoryCacheDuration = memoryCacheDuration ?? TimeSpan.FromMinutes(10);
            this.clock = clock ?? (() => DateTime.UtcNow);
        }

        public static string GetCachePath(string dataDirectory)
        {
            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                return null;
            }

            return Path.Combine(dataDirectory, CacheFolderName, CatalogFileName);
        }

        /// <summary>
        /// Returns the catalog loaded in the last <c>memoryCacheDuration</c>, otherwise loads it and
        /// remembers a successful result. Failures are not cached.
        /// </summary>
        public CatalogLoadResult Load(string dataDirectory)
        {
            lock (sync)
            {
                if (cached != null && clock() - cachedAt < memoryCacheDuration)
                {
                    return cached;
                }

                var result = LoadFresh(dataDirectory);
                if (result.Index != null)
                {
                    cached = result;
                    cachedAt = clock();
                }

                return result;
            }
        }

        private CatalogLoadResult LoadFresh(string dataDirectory)
        {
            var result = new CatalogLoadResult();
            string onlineError;
            try
            {
                result.Index = CatalogParser.Parse(download(CatalogUrl));
                result.Source = "online";
                return result;
            }
            catch (Exception ex)
            {
                onlineError = ex.Message;
            }

            var cachePath = GetCachePath(dataDirectory);
            try
            {
                if (cachePath != null && fileSystem.FileExists(cachePath))
                {
                    result.Index = CatalogParser.Parse(fileSystem.ReadAllBytesShared(cachePath));
                    result.Source = "cache";
                    result.Warning = "Online catalog unavailable (" + onlineError + "); using local cache.";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Warning = "Online catalog unavailable (" + onlineError + "); local cache unreadable (" + ex.Message + ").";
                return result;
            }

            result.Warning = "Online catalog unavailable (" + onlineError + ") and no local cache found.";
            return result;
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Playnite-RecompLauncherLibrary/1.1.0");
            return client;
        }

        private static byte[] Download(string url)
        {
            return http.GetByteArrayAsync(url).GetAwaiter().GetResult();
        }
    }
}
