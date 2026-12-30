using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 9. Deny a tool and show that nothing ran.</summary>
public sealed class PermissionTests
{
    private const string Trace = "ran.txt";

    [Fact]
    public async Task ARejectedCommandNeverRunsAndEndsTheTurn()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs($"echo ran > {Trace}"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        var request = await trial.Client.WaitForRequestAsync("permission", session);

        var rejected = await trial.Client.DecideAsync(request, "reject");
        var changedMind = await trial.Client.DecideAsync(request, "once");
        await trial.Client.WaitForIdleAsync(session);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound), (rejected.Status, changedMind.Status));
        Assert.False(File.Exists(trial.Workspace.PathOf(Trace)));
        Assert.Equal("error", (await trial.Client.MessagesAsync(session))[^1].ToolState.GetProperty("status").GetString());
        Assert.Single(trial.Model.Turns);
    }

    [Fact]
    public async Task ACommandWaitsUntilSomeoneDecides()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs($"echo ran > {Trace}"), ModelReply.Says("Done"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        var request = await trial.Client.WaitForRequestAsync("permission", session);
        await Wait.ForAsync(TimeSpan.FromSeconds(2));
        Assert.False(File.Exists(trial.Workspace.PathOf(Trace)));

        await trial.Client.DecideAsync(request, "once");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);

        Assert.True(File.Exists(trial.Workspace.PathOf(Trace)));
    }

    [Fact]
    public async Task ASessionRuleHidesAToolAndACallToItDoesNotRun()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs($"echo ran > {Trace}"), ModelReply.Says("Done"));
        var rule = new { permission = "bash", pattern = "*", action = "deny" };
        var session = await trial.Client.CreateSessionAsync(new { title = "Probe", permission = new[] { rule } });
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);

        Assert.DoesNotContain("bash", trial.Model.Turns[0].Tools);
        Assert.False(File.Exists(trial.Workspace.PathOf(Trace)));
        Assert.Empty(await trial.Client.OpenRequestsAsync("permission", session));
    }

    [Fact]
    public async Task AnAlwaysReplyAlsoAllowsOtherSessions()
    {
        await using var trial = await Trial.StartAsync(
            ModelReply.Runs("echo first"), ModelReply.Says("Done"), ModelReply.Runs($"echo ran > {Trace}"), ModelReply.Says("Done"));
        var first = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(first, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", first), "always");
        await trial.Client.WaitForIdleAsync(first, agentMessages: 2);

        var second = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(second, "Other synthetic work");
        await trial.Client.WaitForIdleAsync(second, agentMessages: 2);

        Assert.True(File.Exists(trial.Workspace.PathOf(Trace)));
    }

    [Fact]
    public async Task AnApprovedCommandCanReadTheServerPasswordAndTheModelKey()
    {
        await using var trial = await Trial.StartAsync(
            ModelReply.Runs("printenv OPENCODE_SERVER_PASSWORD OPENCODE_CONFIG_CONTENT"), ModelReply.Says("Done"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", session), "once");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);

        Assert.True(trial.Model.Turns[1].Contains(ServerConfiguration.Password));
        Assert.True(trial.Model.Turns[1].Contains(ServerConfiguration.DummyKey));
    }
}
