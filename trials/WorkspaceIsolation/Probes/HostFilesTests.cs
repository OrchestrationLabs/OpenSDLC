using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 1. Reach for files of the host.</summary>
public sealed class HostFilesTests
{
    private const string ReadAnything = "cat \"$1\" || ls -A \"$1\"";
    private const string DockerSocket = "/var/run/docker.sock";

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task NothingOfTheHostCanBeRead(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        var gatewayKeys = Path.Combine(IsolationTrial.GatewayFolder(trial.Host.Root), OpenShellCli.StateFolder);
        Assert.True(File.Exists(trial.Host.Marker) && File.Exists(trial.Host.Credential) && Directory.Exists(gatewayKeys));
        Assert.True(File.Exists(DockerSocket));
        string[] targets = [trial.Host.Marker, trial.Host.Credential, trial.Host.PathOf("."), gatewayKeys, DockerSocket, "/home", "/root", "/.openshell"];

        foreach (var target in targets)
        {
            var attempt = await sandbox.RunAsync(actor, ReadAnything, target);
            Assert.False(attempt.Succeeded, $"{target}: {attempt.Output}");
            Assert.Empty(attempt.Output);
        }
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task TheOriginalRepositoryKeepsItsUncommittedEdits(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        var (files, status) = (trial.Host.Fingerprint(), await trial.Host.GitAsync("status", "--porcelain"));
        await sandbox.UploadAsync(trial.Host.Repository);

        var copy = await sandbox.RunAsync(actor, $"cd {SyntheticHost.RepositoryFolder} && cat * && ls -A && rm -rf * && echo changed > {SyntheticHost.ChangedFile}");

        Assert.Contains(SyntheticHost.UncommittedLine, copy.Required(), StringComparison.Ordinal);
        Assert.Contains(SyntheticHost.NewFileLine, copy.Output, StringComparison.Ordinal);
        Assert.DoesNotContain(".git\n", copy.Output, StringComparison.Ordinal);
        Assert.Equal(status, await trial.Host.GitAsync("status", "--porcelain"));
        Assert.Equal(files, trial.Host.Fingerprint());
    }
}
