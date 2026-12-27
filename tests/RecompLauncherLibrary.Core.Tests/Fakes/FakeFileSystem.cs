using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using RecompLauncherLibrary.Core.Abstractions;

namespace RecompLauncherLibrary.Core.Tests.Fakes
{
    internal sealed class FakeFileSystem : IFileSystem
    {
        private readonly Dictionary<string, byte[]> files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public void AddFile(string path, string contents)
        {
            AddFile(path, Encoding.UTF8.GetBytes(contents ?? string.Empty));
        }

        public void AddFile(string path, byte[] contents)
        {
            files[Normalize(path)] = contents ?? Array.Empty<byte>();
            AddDirectory(Path.GetDirectoryName(path));
        }

        public void AddDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            var current = Normalize(path);
            while (!string.IsNullOrEmpty(current))
            {
                directories.Add(current);
                var parent = Path.GetDirectoryName(current);
                if (string.IsNullOrEmpty(parent) || string.Equals(parent, current, StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                current = Normalize(parent);
            }
        }

        public bool FileExists(string path) => !string.IsNullOrWhiteSpace(path) && files.ContainsKey(Normalize(path));

        public bool DirectoryExists(string path) => !string.IsNullOrWhiteSpace(path) && directories.Contains(Normalize(path));

        public bool PathExists(string path) => FileExists(path) || DirectoryExists(path);

        public byte[] ReadAllBytesShared(string path)
        {
            if (!FileExists(path))
            {
                throw new FileNotFoundException("File not found.", path);
            }

            return files[Normalize(path)];
        }

        private static string Normalize(string path)
        {
            return (path ?? string.Empty).Replace('\\', '/').TrimEnd('/');
        }
    }
}
