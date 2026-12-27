namespace RecompLauncherLibrary.Core.Launch
{
    public sealed class LaunchSpec
    {
        public string Path { get; set; }

        public string Arguments { get; set; }

        public string WorkingDirectory { get; set; }

        public string TrackingPath { get; set; }

        public bool TrackInstallDirectory { get; set; }
    }
}
