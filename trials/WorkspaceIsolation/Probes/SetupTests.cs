using System.Diagnostics;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Measures how long setup and teardown take, and looks for telemetry.</summary>
public sealed class SetupTests(ITestOutputHelper output)
{
    private const int Rounds = 5;

    [Fact]
    public async Task SandboxesComeAndGoWithoutTelemetry()
    {
        var watch = Stopwatch.StartNew();
        await using var trial = await IsolationTrial.StartAsync();
        output.WriteLine($"Host files, mock provider and gateway ready: {watch.ElapsedMilliseconds} ms");

        for (var round = 0; round < Rounds; round++)
        {
            watch.Restart();
            var sandbox = await trial.CreateSandboxAsync();
            var created = watch.ElapsedMilliseconds;
            (await sandbox.RunAsync(Actor.Worker, "true")).Required();
            watch.Restart();
            await sandbox.DeleteAsync();
            await Wait.UntilAsync("the containers are gone", async () => (await sandbox.ContainersAsync(alsoStopped: true)).Count == 0);
            output.WriteLine($"Create: {created} ms. Delete: {watch.ElapsedMilliseconds} ms");
        }

        Assert.Equal(0, trial.Telemetry.Arrivals);
    }
}
