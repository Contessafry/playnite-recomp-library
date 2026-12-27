namespace RecompLauncherLibrary.Core.Abstractions
{
    /// <summary>
    /// Resolves well-known folders used by RecompLauncher default locations and placeholders.
    /// </summary>
    public interface IEnvironmentProvider
    {
        string GetApplicationDataDirectory();

        string GetLocalApplicationDataDirectory();
    }
}
