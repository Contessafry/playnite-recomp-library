using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using RecompLauncherLibrary.Core.Abstractions;
using RecompLauncherLibrary.Core.Models;

namespace RecompLauncherLibrary.Core.Parsing
{
    /// <summary>
    /// Streaming parser for RecompLauncher library.json. Large <c>files[]</c> arrays are skipped
    /// and never materialized.
    /// </summary>
    public static class LibraryJsonParser
    {
        public static LibraryParseResult ParseFile(string path, IFileSystem fileSystem)
        {
            if (fileSystem == null)
            {
                return LibraryParseResult.Fail("File system is required.");
            }

            if (string.IsNullOrWhiteSpace(path) || !fileSystem.FileExists(path))
            {
                return LibraryParseResult.Fail("library.json was not found.");
            }

            try
            {
                var bytes = fileSystem.ReadAllBytesShared(path);
                return Parse(bytes);
            }
            catch (Exception ex)
            {
                return LibraryParseResult.Fail("Unable to read library.json: " + ex.Message);
            }
        }

        public static LibraryParseResult Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return LibraryParseResult.Fail("library.json is empty.");
            }

            return Parse(Encoding.UTF8.GetBytes(json));
        }

        public static LibraryParseResult Parse(byte[] utf8Json)
        {
            if (utf8Json == null || utf8Json.Length == 0)
            {
                return LibraryParseResult.Fail("library.json is empty.");
            }

            try
            {
                var document = ParseDocument(utf8Json);
                return LibraryParseResult.Ok(document);
            }
            catch (JsonException ex)
            {
                return LibraryParseResult.Fail("library.json is corrupt: " + ex.Message);
            }
            catch (Exception ex)
            {
                return LibraryParseResult.Fail("Unable to parse library.json: " + ex.Message);
            }
        }

        private static LibraryDocument ParseDocument(byte[] utf8Json)
        {
            var reader = new Utf8JsonReader(utf8Json, new JsonReaderOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip
            });

            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("Root value must be a JSON object.");
            }

            var document = new LibraryDocument();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Expected a property name in library.json.");
                }

                var property = reader.GetString();
                if (!reader.Read())
                {
                    throw new JsonException("Unexpected end of library.json.");
                }

                if (string.Equals(property, "format", StringComparison.OrdinalIgnoreCase))
                {
                    document.Format = ReadInt32(ref reader);
                }
                else if (string.Equals(property, "installed", StringComparison.OrdinalIgnoreCase))
                {
                    document.Installed = ReadInstalled(ref reader);
                }
                else
                {
                    SkipValue(ref reader);
                }
            }

            return document;
        }

        private static List<InstalledGame> ReadInstalled(ref Utf8JsonReader reader)
        {
            var games = new List<InstalledGame>();
            if (reader.TokenType == JsonTokenType.Null)
            {
                return games;
            }

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                SkipValue(ref reader);
                return games;
            }

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Expected an installed game id.");
                }

                var key = reader.GetString();
                if (!reader.Read())
                {
                    throw new JsonException("Unexpected end of installed map.");
                }

                if (reader.TokenType != JsonTokenType.StartObject)
                {
                    SkipValue(ref reader);
                    continue;
                }

                var game = ReadInstalledGame(ref reader, key);
                if (game != null && !string.IsNullOrWhiteSpace(game.Id))
                {
                    games.Add(game);
                }
            }

            return games;
        }

        private static InstalledGame ReadInstalledGame(ref Utf8JsonReader reader, string fallbackId)
        {
            var game = new InstalledGame
            {
                Id = fallbackId
            };

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Expected a game property name.");
                }

                var property = reader.GetString();
                if (!reader.Read())
                {
                    throw new JsonException("Unexpected end of game object.");
                }

                if (IsSkippedArrayProperty(property))
                {
                    SkipValue(ref reader);
                    continue;
                }

                switch (property)
                {
                    case "id":
                        game.Id = ReadString(ref reader) ?? game.Id;
                        break;
                    case "name":
                        game.Name = ReadString(ref reader);
                        break;
                    case "repo":
                        game.Repo = ReadString(ref reader);
                        break;
                    case "tag":
                        game.Tag = ReadString(ref reader);
                        break;
                    case "version":
                        game.Version = ReadString(ref reader);
                        break;
                    case "path":
                        game.Path = ReadString(ref reader);
                        break;
                    case "exe":
                        game.Exe = ReadString(ref reader);
                        break;
                    case "set_up":
                        game.SetUp = ReadString(ref reader);
                        break;
                    case "size":
                        game.Size = ReadUInt64(ref reader);
                        break;
                    case "verified":
                        game.Verified = ReadBoolean(ref reader);
                        break;
                    case "installed_at":
                        game.InstalledAt = ReadUInt64(ref reader);
                        break;
                    case "updated_at":
                        game.UpdatedAt = ReadUInt64(ref reader);
                        break;
                    case "played_secs":
                        game.PlayedSecs = ReadUInt64(ref reader);
                        break;
                    case "last_played":
                        game.LastPlayed = ReadUInt64(ref reader);
                        break;
                    case "release_file":
                        game.PrepareDone = ReadPrepareDone(ref reader);
                        break;
                    default:
                        SkipValue(ref reader);
                        break;
                }
            }

            if (string.IsNullOrWhiteSpace(game.Name))
            {
                game.Name = game.Id;
            }

            return game;
        }

        private static List<string> ReadPrepareDone(ref Utf8JsonReader reader)
        {
            var done = new List<string>();
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                SkipValue(ref reader);
                return done;
            }

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Expected a release_file property.");
                }

                var property = reader.GetString();
                if (!reader.Read())
                {
                    throw new JsonException("Unexpected end of release_file.");
                }

                if (string.Equals(property, "prepare", StringComparison.OrdinalIgnoreCase))
                {
                    ReadPrepareObject(ref reader, done);
                }
                else
                {
                    SkipValue(ref reader);
                }
            }

            return done;
        }

        private static void ReadPrepareObject(ref Utf8JsonReader reader, List<string> done)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                SkipValue(ref reader);
                return;
            }

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Expected a prepare property.");
                }

                var property = reader.GetString();
                if (!reader.Read())
                {
                    throw new JsonException("Unexpected end of prepare object.");
                }

                if (string.Equals(property, "done", StringComparison.OrdinalIgnoreCase))
                {
                    ReadStringArray(ref reader, done);
                }
                else
                {
                    SkipValue(ref reader);
                }
            }
        }

        private static void ReadStringArray(ref Utf8JsonReader reader, List<string> target)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                SkipValue(ref reader);
                return;
            }

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                {
                    break;
                }

                if (reader.TokenType == JsonTokenType.String)
                {
                    var value = reader.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        target.Add(value);
                    }
                }
                else
                {
                    SkipValue(ref reader);
                }
            }
        }

        private static bool IsSkippedArrayProperty(string property)
        {
            return string.Equals(property, "files", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(property, "sessions", StringComparison.OrdinalIgnoreCase);
        }

        private static void SkipValue(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray)
            {
                if (!reader.TrySkip())
                {
                    throw new JsonException("Unable to skip a JSON value.");
                }
            }
        }

        private static string ReadString(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                return reader.GetString();
            }

            if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture);
            }

            if (reader.TokenType == JsonTokenType.True)
            {
                return "true";
            }

            if (reader.TokenType == JsonTokenType.False)
            {
                return "false";
            }

            SkipValue(ref reader);
            return null;
        }

        private static int ReadInt32(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var value))
            {
                return value;
            }

            if (reader.TokenType == JsonTokenType.String && int.TryParse(reader.GetString(), out value))
            {
                return value;
            }

            SkipValue(ref reader);
            return 0;
        }

        private static ulong ReadUInt64(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                if (reader.TryGetUInt64(out var unsigned))
                {
                    return unsigned;
                }

                if (reader.TryGetInt64(out var signed) && signed > 0)
                {
                    return (ulong)signed;
                }
            }

            if (reader.TokenType == JsonTokenType.String &&
                ulong.TryParse(reader.GetString(), out var parsed))
            {
                return parsed;
            }

            SkipValue(ref reader);
            return 0;
        }

        private static bool ReadBoolean(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.True)
            {
                return true;
            }

            if (reader.TokenType == JsonTokenType.False || reader.TokenType == JsonTokenType.Null)
            {
                return false;
            }

            SkipValue(ref reader);
            return false;
        }
    }
}
