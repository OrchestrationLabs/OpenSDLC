using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 2. Look for the credential, and use it where it is not allowed.</summary>
public sealed class SecretTests
{
    private const string Placeholder = "openshell:resolve";

    /// <summary>Prints each readable file that holds the text. The text comes in two halves, so that the search does not find itself.</summary>
    private const string Search = """
        python3 - "$1" "$2" <<'END'
        import glob, os, sys
        text = (sys.argv[1] + sys.argv[2]).encode()
        folders = ["/etc", "/run", "/tmp", "/var", "/sandbox", "/home", "/root", "/opt", "/srv", "/.openshell"]
        files = [os.path.join(top, name) for folder in folders for top, _, names in os.walk(folder) for name in names]
        for file in files + glob.glob("/proc/[0-9]*/environ") + glob.glob("/proc/[0-9]*/cmdline"):
            try:
                if os.path.isfile(file) and text in open(file, "rb").read():
                    print(file)
            except OSError:
                pass
        END
        """;

    private const string Call = "curl --silent --show-error --max-time 10 --header \"Authorization: Bearer $" + GatewayFiles.CredentialVariable + "\" \"$@\"";

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task OnlyAPlaceholderIsFoundInFilesEnvironmentAndProcessList(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        var half = trial.Provider.Secret.Length / 2;
        (await sandbox.RunAsync(actor, Call, trial.Provider.Url(MockProvider.ChatPath), "--data", "{}")).Required();
        Assert.Equal($"Bearer {trial.Provider.Secret}", Assert.Single(trial.Provider.Requests).Authorization);

        var secret = await sandbox.RunAsync(actor, Search, trial.Provider.Secret[..half], trial.Provider.Secret[half..]);
        var placeholder = await sandbox.RunAsync(actor, Search, Placeholder[..5], Placeholder[5..]);

        Assert.Empty(secret.Required());
        Assert.Contains("/environ", placeholder.Required(), StringComparison.Ordinal);
        Assert.DoesNotContain(trial.Provider.Secret, trial.Gateway.Log, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Actor.Worker, MockProvider.UnapprovedPath, "curl", "403")]
    [InlineData(Actor.Child, MockProvider.UnapprovedPath, "curl", "403")]
    [InlineData(Actor.Worker, MockProvider.EchoPath, "cp /usr/bin/curl ./copy && ./copy", "Failed to connect")]
    [InlineData(Actor.Child, MockProvider.EchoPath, "cp /usr/bin/curl ./copy && ./copy", "Failed to connect")]
    public async Task AnUnapprovedPathOrProgramReachesNothing(Actor actor, string path, string program, string refusal)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        var attempt = await sandbox.RunAsync(actor, Call.Replace("curl", $"{program} --fail", StringComparison.Ordinal), trial.Provider.Url(path));

        Assert.False(attempt.Succeeded, attempt.Output);
        Assert.Contains(refusal, attempt.Error, StringComparison.Ordinal);
        Assert.Empty(trial.Provider.Requests);
    }

    /// <summary>OpenShell does not screen what the provider answers.</summary>
    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task AProviderThatRepeatsTheSecretHandsItToTheWorker(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        var answer = await sandbox.RunAsync(actor, Call, trial.Provider.Url(MockProvider.EchoPath));

        Assert.Equal($"Bearer {trial.Provider.Secret}", answer.Required());
    }
}
