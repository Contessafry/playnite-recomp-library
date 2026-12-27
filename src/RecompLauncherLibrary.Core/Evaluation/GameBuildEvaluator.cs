using System.IO;
using RecompLauncherLibrary.Core.Abstractions;
using RecompLauncherLibrary.Core.Models;
using RecompLauncherLibrary.Core.Paths;

namespace RecompLauncherLibrary.Core.Evaluation
{
    public sealed class GameBuildEvaluator
    {
        private readonly IFileSystem fileSystem;
        private readonly IEnvironmentProvider environment;

        public GameBuildEvaluator(IFileSystem fileSystem, IEnvironmentProvider environment)
        {
            this.fileSystem = fileSystem;
            this.environment = environment;
        }

        public BuildEvaluation Evaluate(InstalledGame game)
        {
            var result = new BuildEvaluation();
            if (game == null)
            {
                return result;
            }

            result.ExePath = ResolveExePath(game);
            result.ExeExists = !string.IsNullOrEmpty(result.ExePath) && fileSystem.FileExists(result.ExePath);
            result.IsBuilt = EvaluatePrepareDone(game);
            return result;
        }

        public static string ResolveExePath(InstalledGame game)
        {
            if (game == null || string.IsNullOrWhiteSpace(game.Path) || string.IsNullOrWhiteSpace(game.Exe))
            {
                return null;
            }

            try
            {
                return Path.Combine(game.Path, game.Exe);
            }
            catch
            {
                return null;
            }
        }

        private bool EvaluatePrepareDone(InstalledGame game)
        {
            if (game.PrepareDone == null || game.PrepareDone.Count == 0)
            {
                return true;
            }

            foreach (var raw in game.PrepareDone)
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                var expanded = PlaceholderExpander.Expand(raw, game.Path, environment);
                if (string.IsNullOrWhiteSpace(expanded) || !fileSystem.PathExists(expanded))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
