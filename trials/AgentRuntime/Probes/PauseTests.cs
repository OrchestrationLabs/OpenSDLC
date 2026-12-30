using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 4. Pause and resume, or show that OpenCode cannot.</summary>
public sealed class PauseTests
{
    [Fact]
    public async Task TheServerApiOffersNoWayToPauseOrResumeASession()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));

        var paths = (await trial.Client.GetAsync("/doc")).Json.GetProperty("paths").EnumerateObject()
            .Select(path => path.Name).ToList();

        Assert.Contains("/session/{sessionID}/abort", paths);
        Assert.DoesNotContain(paths, path => path.Contains("pause", StringComparison.OrdinalIgnoreCase)
            || path.Contains("resume", StringComparison.OrdinalIgnoreCase)
            || path.Contains("suspend", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task AnAbortedSessionTakesNewInputButItsCommandDoesNotContinue()
    {
        await using var trial = await Trial.StartAsync(
            ModelReply.Runs("sleep 2; echo finished > finished.txt"), ModelReply.Says("Continued"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", session), "once");
        await trial.Client.AbortAsync(session);

        await trial.Client.PromptAsync(session, "Continue");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);
        await Wait.ForAsync(TimeSpan.FromSeconds(3));

        Assert.False(File.Exists(trial.Workspace.PathOf("finished.txt")));
        Assert.True(trial.Model.Turns[1].Contains("Synthetic work"));
        Assert.Equal("Continued", (await trial.Client.MessagesAsync(session))[^1].Text);
    }
}
