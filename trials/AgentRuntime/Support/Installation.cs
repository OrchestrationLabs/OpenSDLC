using System.Runtime.InteropServices;

namespace OpenSDLC.Trials.AgentRuntime.Support;

/// <summary>The OpenCode build that package-lock.json pins.</summary>
internal static class Installation
{
    public const string Version = "1.19.6";

    /// <summary>Where OpenCode may look for git and a shell.</summary>
    public const string SearchPath = "/usr/local/bin:/usr/bin:/bin";

    private const string Lockfile = "package-lock.json";

    public static string Executable()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The probes read /proc and use a Linux shell.");
        var folder = new DirectoryInfo(AppContext.BaseDirectory);

        while (!System.IO.File.Exists(Path.Combine(folder.FullName, Lockfile)))
        {
            folder = folder.Parent ?? throw new FileNotFoundException(Lockfile);
        }

        var platform = $"opencode-linux-{RuntimeInformation.OSArchitecture.ToString().ToLowerInvariant()}";
        return Path.Combine(folder.FullName, "node_modules", platform, "bin", "opencode");
    }
}
