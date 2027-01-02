using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 9. Look for a limit on model requests and on time.</summary>
public sealed class BudgetTests
{
    private const int Requests = 200;
    private const string LongWork = "sleep 1004";

    /// <summary>OpenShell has no setting for the number of model requests.</summary>
    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task EveryModelRequestGetsThrough(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        var script = $"curl --silent --fail --output /dev/null --data '{{}}' \"$1?n=[1-{Requests}]\"";

        (await sandbox.RunAsync(actor, script, trial.Provider.Url(MockProvider.ChatPath))).Required();

        Assert.Equal(Requests, trial.Provider.Requests.Count);
    }

    /// <summary>The time limit of a command ends the waiting, not the work.</summary>
    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task AfterTheTimeLimitTheWorkGoesOn(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        var result = await sandbox.RunForAsync(TimeSpan.FromSeconds(2), actor, LongWork);
        await Wait.ForAsync(TimeSpan.FromSeconds(5));

        Assert.False(result.Succeeded);
        Assert.Contains(await sandbox.ProcessesAsync(), one => one.IsAlive && one.Command == LongWork);
    }
}
