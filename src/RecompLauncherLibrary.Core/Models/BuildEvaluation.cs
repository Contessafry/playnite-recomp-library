namespace RecompLauncherLibrary.Core.Models
{
    public sealed class BuildEvaluation
    {
        public bool ExeExists { get; set; }

        public bool IsBuilt { get; set; }

        public bool IsInstalled
        {
            get { return ExeExists && IsBuilt; }
        }

        public string ExePath { get; set; }
    }
}
