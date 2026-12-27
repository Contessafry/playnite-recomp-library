using System;
using RecompLauncherLibrary.Core.Abstractions;
using RecompLauncherLibrary.Core.Catalog;
using RecompLauncherLibrary.Core.Evaluation;
using RecompLauncherLibrary.Core.Metadata;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Parsing;
using RecompLauncherLibrary.Core.Paths;

namespace RecompLauncherLibrary.Core.Import
{
    public sealed class LibraryImporter
    {
        private readonly IFileSystem fileSystem;
        private readonly IEnvironmentProvider environment;
        private readonly GameBuildEvaluator evaluator;
        private readonly GameMetadataBuilder metadataBuilder;
        private readonly CatalogLoader catalogLoader;

        public LibraryImporter(IFileSystem fileSystem, IEnvironmentProvider environment, CatalogLoader catalogLoader = null)
        {
            this.catalogLoader = catalogLoader;
            this.fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
            this.environment = environment ?? throw new ArgumentNullException(nameof(environment));
            evaluator = new GameBuildEvaluator(fileSystem, environment);
            metadataBuilder = new GameMetadataBuilder(fileSystem);
        }

        public ImportResult Import(RecompLauncherLibrarySettings settings)
        {
            var result = new ImportResult();
            settings = settings ?? new RecompLauncherLibrarySettings();

            try
            {
                var libraryPath = DefaultPaths.ResolveLibraryJsonPath(settings, environment);
                if (string.IsNullOrWhiteSpace(libraryPath) || !fileSystem.FileExists(libraryPath))
                {
                    result.Warnings.Add("RecompLauncher library.json was not found.");
                    return result;
                }

                var parsed = LibraryJsonParser.ParseFile(libraryPath, fileSystem);
                if (!parsed.Success)
                {
                    result.Warnings.Add(parsed.Error ?? "Unable to parse library.json.");
                    return result;
                }

                if (parsed.Document.Format != 0 && parsed.Document.Format != 4)
                {
                    result.Warnings.Add("library.json format " + parsed.Document.Format + " is not format 4; attempting to import installed entries anyway.");
                }

                var coversDirectory = DefaultPaths.GetCoversDirectory(libraryPath);
                var catalog = LoadCatalog(libraryPath, result);
                foreach (var game in parsed.Document.Installed)
                {
                    if (game == null || string.IsNullOrWhiteSpace(game.Id))
                    {
                        continue;
                    }

                    result.LibraryGames[game.Id] = game;

                    try
                    {
                        var evaluation = evaluator.Evaluate(game);
                        if (settings.ImportOnlyBuiltGames && !evaluation.IsInstalled)
                        {
                            continue;
                        }

                        var imported = metadataBuilder.Build(game, evaluation, settings, coversDirectory);
                        if (catalog != null)
                        {
                            CatalogMetadata.Apply(imported, catalog.Find(game.Id, game.Repo));
                        }

                        result.Games.Add(imported);
                    }
                    catch (Exception ex)
                    {
                        result.Warnings.Add("Skipped game '" + game.Id + "': " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Warnings.Add("Library import failed: " + ex.Message);
            }

            return result;
        }

        private CatalogIndex LoadCatalog(string libraryPath, ImportResult result)
        {
            try
            {
                var loader = catalogLoader ?? new CatalogLoader(fileSystem);
                var loaded = loader.Load(DefaultPaths.GetDataDirectory(libraryPath));
                if (!string.IsNullOrEmpty(loaded.Warning))
                {
                    result.Warnings.Add(loaded.Warning);
                }

                result.Catalog = loaded.Index;
                return loaded.Index;
            }
            catch (Exception ex)
            {
                result.Warnings.Add("Catalog metadata unavailable: " + ex.Message);
                return null;
            }
        }
    }
}
