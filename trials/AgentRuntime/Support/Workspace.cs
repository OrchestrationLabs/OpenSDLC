using System.Diagnostics;

namespace OpenSDLC.Trials.AgentRuntime.Support;

/// <summary>A throwaway folder with a Git repository of synthetic files and an empty home for OpenCode.</summary>
internal sealed class Workspace : IDisposable
{
    public const string ChangedFile = "greeting.txt";
    public const string DeletedFile = "farewell.txt";

    private Workspace(string root) => Root = root;

    public string Root { get; }

    public string Repository => Path.Combine(Root, "repository");

    public string Home => Path.Combine(Root, "home");

    public string Temporary => Path.Combine(Root, "tmp");

    public static async Task<Workspace> CreateAsync()
    {
        var workspace = new Workspace(Path.Combine(Path.GetTempPath(), $"opensdlc-agent-trial-{Guid.NewGuid():N}"));
        Directory.CreateDirectory(workspace.Repository);
        Directory.CreateDirectory(workspace.Home);
        Directory.CreateDirectory(workspace.Temporary);
        await File.WriteAllTextAsync(workspace.PathOf(ChangedFile), "hello\n");
        await File.WriteAllTextAsync(workspace.PathOf(DeletedFile), "bye\n");
        await workspace.GitAsync("init", "--quiet", "--initial-branch=main");
        await workspace.GitAsync("add", "--all");
        await workspace.GitAsync("commit", "--quiet", "--message=Base");
        return workspace;
    }

    public string PathOf(string name) => Path.Combine(Repository, name);

    /// <summary>Runs git and fails the test when git refuses.</summary>
    public async Task<string> GitAsync(params string[] arguments)
    {
        var output = await TryGitAsync(arguments);
        Assert.True(output is not null, $"git {arguments[0]} failed.");
        return output;
    }

    /// <summary>Runs git with none of the machine's own configuration. Returns null when git refuses.</summary>
    public async Task<string?> TryGitAsync(params string[] arguments)
    {
        string[] identity = ["-c", "user.name=Trial", "-c", "user.email=trial@example.invalid"];
        var start = new ProcessStartInfo("git", [.. identity, .. arguments])
        {
            WorkingDirectory = Repository,
            RedirectStandardOutput = true,
        };
        start.Environment.Clear();
        start.Environment["PATH"] = Installation.SearchPath;
        start.Environment["HOME"] = Home;

        using var git = Process.Start(start)!;
        var output = await git.StandardOutput.ReadToEndAsync();
        await git.WaitForExitAsync();
        return git.ExitCode == 0 ? output : null;
    }

    public void Dispose()
    {
        AgentProcess.EndAll(Repository);
        Directory.Delete(Root, recursive: true);
    }
}
