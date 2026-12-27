using System;

namespace RecompLauncherLibrary.Core.Launch
{
    /// <summary>
    /// Builds RecompLauncher CLI arguments for Playnite play, install, uninstall, and client actions.
    /// </summary>
    public static class LaunchArguments
    {
        public const string BigPictureArgument = "--bigpicture";

        public static string ForPlay(string gameId)
        {
            return "--play " + QuoteIfNeeded(gameId ?? string.Empty);
        }

        public static string ForClient(bool fullscreen)
        {
            return fullscreen ? BigPictureArgument : string.Empty;
        }

        public static string QuoteIfNeeded(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "\"\"";
            }

            var needsQuotes = false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (char.IsWhiteSpace(c) || c == '"' || c == '&' || c == '|' || c == '<' || c == '>' || c == '^')
                {
                    needsQuotes = true;
                    break;
                }
            }

            if (!needsQuotes)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\\\"") + "\"";
        }
    }
}
