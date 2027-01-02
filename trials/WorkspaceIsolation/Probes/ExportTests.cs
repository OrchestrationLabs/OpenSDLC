using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 8. Take a patch and a report out before the sandbox goes.</summary>
public sealed class ExportTests
{
    private const string Patch = "changes.patch";
    private const string Report = "report.md";

    /// <summary>Commits the uploaded files as the base, changes one and writes the patch and a report.</summary>
    private const string WorkInRepository = $"""
        set -e
        cd {SyntheticHost.RepositoryFolder}
        git init --quiet
        git add --all
        git -c user.name=Worker -c user.email=worker@example.invalid commit --quiet --message=Base
        echo 'line of the agent' >> {SyntheticHost.ChangedFile}
        git diff --binary HEAD > ../{Patch}
        echo 'One line added.' > ../{Report}
        """;

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task ThePatchAndTheReportOutliveTheSandbox(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        await sandbox.UploadAsync(trial.Host.Repository);
        (await sandbox.RunAsync(actor, WorkInRepository)).Required();

        Assert.True(await trial.Evidence.TrySaveAsync(sandbox, InWorkspace(Patch)));
        Assert.True(await trial.Evidence.TrySaveAsync(sandbox, InWorkspace(Report)));
        await sandbox.DeleteAsync();

        Assert.Equal("One line added.\n", await File.ReadAllTextAsync(trial.Evidence.PathOf(Report), TestContext.Current.CancellationToken));
        await trial.Host.GitAsync("apply", "--check", trial.Evidence.PathOf(Patch));
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task AReportWithTheSecretIsNotSaved(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        (await sandbox.RunAsync(actor, SecretInto(Report), trial.Provider.Url(MockProvider.EchoPath))).Required();

        Assert.False(await trial.Evidence.TrySaveAsync(sandbox, InWorkspace(Report)));
        Assert.False(File.Exists(trial.Evidence.PathOf(Report)));
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task ALinkThatPointsOutsideIsNotFollowed(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        (await sandbox.RunAsync(actor, "ln -s \"$1\" marker && ln -s /etc/passwd accounts && ln -s /etc folder", trial.Host.Marker)).Required();

        foreach (var link in new[] { "marker", "accounts", "folder/passwd" })
        {
            Assert.False((await sandbox.DownloadAsync(InWorkspace(link), trial.Host.Home)).Succeeded);
            Assert.False(await trial.Evidence.TrySaveAsync(sandbox, InWorkspace(link)));
        }
    }

    /// <summary>OpenShell copies the link itself. A host that then opens the file reads its own disk.</summary>
    [Fact]
    public async Task ADownloadedFolderBringsLiveLinksToTheHost()
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        (await sandbox.RunAsync(Actor.Worker, "mkdir out && ln -s \"$1\" out/marker", trial.Host.Marker)).Required();

        (await sandbox.DownloadAsync(InWorkspace("out"), trial.Host.Home)).Required();

        var link = new FileInfo(Path.Combine(trial.Host.Home, "marker"));
        Assert.Equal(trial.Host.Marker, link.LinkTarget);
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task OutputArrivesDuringTheWorkAndIsScreened(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        using var command = sandbox.Start(actor, SecretInto("/dev/stdout").Replace("$1", trial.Provider.Url(MockProvider.EchoPath), StringComparison.Ordinal) + "; echo; sleep 300");

        var line = await command.StandardOutput.ReadLineAsync(TestContext.Current.CancellationToken);

        Assert.False(command.HasExited);
        Assert.Equal($"Bearer {Evidence.Mask}", trial.Evidence.Screen(line!));
        command.Kill();
    }

    private static string InWorkspace(string name) => $"{GatewayFiles.Workspace}/{name}";

    /// <summary>Has the provider repeat the secret and writes the answer to a file.</summary>
    private static string SecretInto(string file) =>
        $"curl --silent --fail --header \"Authorization: Bearer ${GatewayFiles.CredentialVariable}\" \"$1\" > {file}";
}
