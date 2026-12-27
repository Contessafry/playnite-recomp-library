using System;
using System.IO;
using System.Threading;
using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.IO
{
    public sealed class PhysicalFileSystem : IFileSystem
    {
        private const int MaxAttempts = 4;
        private const int RetryDelayMs = 150;

        public bool FileExists(string path)
        {
            return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
        }

        public bool DirectoryExists(string path)
        {
            return !string.IsNullOrWhiteSpace(path) && Directory.Exists(path);
        }

        public bool PathExists(string path)
        {
            return FileExists(path) || DirectoryExists(path);
        }

        public byte[] ReadAllBytesShared(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Path is required.", nameof(path));
            }

            Exception last = null;
            for (var attempt = 0; attempt < MaxAttempts; attempt++)
            {
                try
                {
                    using (var stream = new FileStream(
                        path,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete))
                    using (var buffer = new MemoryStream())
                    {
                        stream.CopyTo(buffer);
                        return buffer.ToArray();
                    }
                }
                catch (IOException ex)
                {
                    last = ex;
                    if (attempt < MaxAttempts - 1)
                    {
                        Thread.Sleep(RetryDelayMs);
                    }
                }
            }

            throw last ?? new IOException("Unable to read file: " + path);
        }
    }
}
