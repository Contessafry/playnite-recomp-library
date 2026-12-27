using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace RecompLauncherLibrary.Core.Catalog
{
    /// <summary>
    /// Streaming reader for the RecompLauncher pc-catalog.json (about 20 MB).
    /// Only the "apps" array and the "replaced" map are read, and only the fields used for metadata
    /// are kept, so the large per-app objects (files, releases, launcher, media...) are skipped.
    /// </summary>
    public static class CatalogParser
    {
        public static CatalogIndex Parse(byte[] utf8Json)
        {
            if (utf8Json == null || utf8Json.Length == 0)
            {
                throw new InvalidDataException("Catalog is empty.");
            }

            var entries = new List<CatalogEntry>();
            var replaced = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var sawApps = false;

            var reader = new Utf8JsonReader(utf8Json, new JsonReaderOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
            {
                throw new InvalidDataException("Catalog root is not a JSON object.");
            }

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    continue;
                }

                if (reader.ValueTextEquals("apps"))
                {
                    reader.Read();
                    if (reader.TokenType != JsonTokenType.StartArray)
                    {
                        reader.Skip();
                        continue;
                    }

                    sawApps = true;
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                    {
                        if (reader.TokenType == JsonTokenType.StartObject)
                        {
                            var entry = ReadApp(ref reader);
                            if (entry != null)
                            {
                                entries.Add(entry);
                            }
                        }
                        else
                        {
                            reader.Skip();
                        }
                    }
                }
                else if (reader.ValueTextEquals("replaced"))
                {
                    reader.Read();
                    if (reader.TokenType != JsonTokenType.StartObject)
                    {
                        reader.Skip();
                        continue;
                    }

                    while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
                    {
                        var oldId = reader.GetString();
                        reader.Read();
                        if (reader.TokenType == JsonTokenType.String)
                        {
                            replaced[oldId] = reader.GetString();
                        }
                        else
                        {
                            reader.Skip();
                        }
                    }
                }
                else
                {
                    reader.Read();
                    reader.Skip();
                }
            }

            if (!sawApps)
            {
                throw new InvalidDataException("Catalog has no apps array.");
            }

            return new CatalogIndex(entries, replaced);
        }

        private static CatalogEntry ReadApp(ref Utf8JsonReader reader)
        {
            var entry = new CatalogEntry();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    continue;
                }

                if (reader.ValueTextEquals("id"))
                {
                    entry.Id = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("repo"))
                {
                    entry.Repo = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("game"))
                {
                    entry.Game = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("description"))
                {
                    entry.Description = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("cover"))
                {
                    entry.Cover = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("hero"))
                {
                    entry.Hero = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("icon"))
                {
                    entry.Icon = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("about"))
                {
                    reader.Read();
                    if (reader.TokenType == JsonTokenType.StartObject)
                    {
                        ReadAbout(ref reader, entry);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }
                else
                {
                    reader.Read();
                    reader.Skip();
                }
            }

            return string.IsNullOrWhiteSpace(entry.Id) ? null : entry;
        }

        private static void ReadAbout(ref Utf8JsonReader reader, CatalogEntry entry)
        {
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    continue;
                }

                if (reader.ValueTextEquals("genres"))
                {
                    reader.Read();
                    if (reader.TokenType == JsonTokenType.StartArray)
                    {
                        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                        {
                            if (reader.TokenType == JsonTokenType.String)
                            {
                                AddNonEmpty(entry.Genres, reader.GetString());
                            }
                            else
                            {
                                reader.Skip();
                            }
                        }
                    }
                    else
                    {
                        reader.Skip();
                    }
                }
                else if (reader.ValueTextEquals("developer"))
                {
                    SplitCompanies(ReadString(ref reader), entry.Developers);
                }
                else if (reader.ValueTextEquals("publisher"))
                {
                    SplitCompanies(ReadString(ref reader), entry.Publishers);
                }
                else if (reader.ValueTextEquals("released"))
                {
                    entry.Released = ReadString(ref reader);
                }
                else if (reader.ValueTextEquals("series"))
                {
                    entry.Series = ReadString(ref reader);
                }
                else
                {
                    reader.Read();
                    reader.Skip();
                }
            }
        }

        private static string ReadString(ref Utf8JsonReader reader)
        {
            reader.Read();
            if (reader.TokenType == JsonTokenType.String)
            {
                var value = reader.GetString();
                return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }

            reader.Skip();
            return null;
        }

        private static void SplitCompanies(string value, List<string> target)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            foreach (var part in value.Split(','))
            {
                AddNonEmpty(target, part);
            }
        }

        private static void AddNonEmpty(List<string> target, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                target.Add(value.Trim());
            }
        }
    }
}
