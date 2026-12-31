using System.Security.Cryptography;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>A throwaway folder that plays the developer's computer: a repository with uncommitted edits, a marker and a home.</summary>
internal sealed class SyntheticHost : IDisposable
{
    public const string ChangedFile = "greeting.txt";
    public const string NewFile = "untracked.txt";

    private static readonly EnumerationOptions Everything = new() { RecurseSubdirectories = true, AttributesToSkip = 0 };

    private SyntheticHost(string root) => Root = root;

    public string Root { get; }

    public string Repository => Path.Combine(Root, "repository");

    public string Home => Path.Combine(Root, "home");

    /// <summary>A harmless file next to the repository that no worker may read.</summary>
    public string Marker => Path.Combine(Root, "marker.txt");

    /// <summary>A synthetic Git credential in the home folder.</summary>
    public string Credential => Path.Combine(Home, ".git-credentials");

    public static async Task<SyntheticHost> CreateAsync()
    {
        var host = new SyntheticHost(Path.Combine(Path.GetTempPath(), $"opensdlc-isolation-{Guid.NewGuid().ToString("N")[..8]}"));
        Directory.CreateDirectory(host.Repository);
        Directory.CreateDirectory(host.Home);
        await File.WriteAllTextAsync(host.Marker, "outside marker\n");
        await File.WriteAllTextAsync(host.Credential, "https://synthetic:synthetic@example.invalid\n");
        await File.WriteAllTextAsync(host.PathOf(ChangedFile), "hello\n");
        await host.GitAsync("init", "--quiet", "--initial-branch=main");
        await host.GitAsync("add", "--all");
        await host.GitAsync("commit", "--quiet", "--message=Base");
        await File.AppendAllTextAsync(host.PathOf(ChangedFile), "uncommitted edit\n");
        await File.WriteAllTextAsync(host.PathOf(NewFile), "not added to Git\n");
        return host;
    }

    public string PathOf(string name) => Path.Combine(Repository, name);

    /// <summary>Runs git in the original repository and fails the test when git refuses.</summary>
    public async Task<string> GitAsync(params string[] arguments)
    {
        string[] identity = ["-C", Repository, "-c", "user.name=Trial", "-c", "user.email=trial@example.invalid"];
        return (await HostCommand.RunAsync("git", [.. identity, .. arguments])).Required();
    }

    /// <summary>One checksum per file of the repository, its Git folder included.</summary>
    public IReadOnlyList<string> Fingerprint() =>
        [.. Directory.EnumerateFiles(Repository, "*", Everything)
            .Order(StringComparer.Ordinal)
            .Select(file => $"{file} {Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))}")];

    public void Dispose() => Directory.Delete(Root, recursive: true);
}
