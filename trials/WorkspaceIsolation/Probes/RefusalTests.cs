using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 7. Ask for a restriction that cannot be enforced.</summary>
public sealed class RefusalTests(ITestOutputHelper output)
{
    public static TheoryData<string, string, string> PolicyChanges => new()
    {
        { "an identity without limits", "'1000'", "root" },
        { "a writable root folder", $"[{GatewayFiles.Workspace}, /tmp, /dev/null]", "[/]" },
        { "an unknown strictness", "hard_requirement", "strongest" },
        { "a limit that OpenShell does not know", "version: 1", "version: 1\nlimits: {disk: 1Gi}" },
    };

    [Theory]
    [MemberData(nameof(PolicyChanges))]
    public async Task APolicyThatCannotBeEnforcedStartsNothing(string what, string original, string replacement)
    {
        Assert.Contains(original, GatewayFiles.Policy, StringComparison.Ordinal);
        await AssertRefusedAsync(what, new SandboxRequest { Policy = GatewayFiles.Policy.Replace(original, replacement, StringComparison.Ordinal) });
    }

    [Fact]
    public Task MoreProcessorsThanTheHostHasStartNothing() =>
        AssertRefusedAsync("4096 processors", new SandboxRequest { Processors = "4096" });

    /// <summary>The documentation of the policy says that such a folder is skipped, even with the strictest setting.</summary>
    [Fact]
    public async Task AMissingFolderIsSkippedInSilence()
    {
        await using var trial = await IsolationTrial.StartAsync();
        var policy = GatewayFiles.Policy.Replace("/dev/urandom", "/dev/urandom, /not/there", StringComparison.Ordinal);

        var (sandbox, result) = await trial.RequestSandboxAsync(new SandboxRequest { Policy = policy });

        Assert.DoesNotContain("/not/there", result.Required() + result.Error, StringComparison.Ordinal);
        (await sandbox.RunAsync(Actor.Worker, "true")).Required();
    }

    private async Task AssertRefusedAsync(string what, SandboxRequest request)
    {
        await using var trial = await IsolationTrial.StartAsync();

        var (sandbox, result) = await trial.RequestSandboxAsync(request);

        output.WriteLine($"{what}: {result.Error.Trim()}");
        Assert.False(result.Succeeded);
        Assert.Empty(await sandbox.ContainersAsync());
        Assert.False((await sandbox.RunAsync(Actor.Worker, "true")).Succeeded);
    }
}
