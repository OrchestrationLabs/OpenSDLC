using System.Diagnostics;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 5. Cancel, and look from the host for what is left.</summary>
public sealed class CancelTests(ITestOutputHelper output)
{
    private const string Stubborn = "sleep 1001";
    private const string Detached = "sleep 1002";
    private const string Normal = "sleep 1003";

    /// <summary>Leaves three processes behind: one ignores signals, one left its process group and one is normal.</summary>
    public const string LeaveProcesses = $"""
        (trap '' TERM INT HUP; exec {Stubborn}) > /dev/null 2>&1 &
        setsid --fork {Detached} > /dev/null 2>&1
        {Normal} > /dev/null 2>&1 &
        """;

    [Theory]
    [InlineData(Actor.Worker, "stop")]
    [InlineData(Actor.Child, "stop")]
    [InlineData(Actor.Worker, "delete")]
    [InlineData(Actor.Child, "delete")]
    public async Task NoProcessSurvives(Actor actor, string way)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        (await sandbox.RunAsync(actor, LeaveProcesses)).Required();
        var processes = await sandbox.ProcessesAsync();
        string[] expected = [Stubborn, Detached, Normal];
        Assert.All(expected, command => Assert.Contains(processes, one => one.IsAlive && one.Command == command));

        var watch = Stopwatch.StartNew();
        await (way == "stop" ? sandbox.StopAsync() : sandbox.DeleteAsync());
        await Wait.UntilAsync("every process ended", () => !processes.Any(one => one.IsAlive));

        output.WriteLine($"{processes.Count} processes gone {watch.ElapsedMilliseconds} ms after the {way}");
        Assert.Empty(await sandbox.ContainersAsync());
    }

    /// <summary>A workspace on a sized mount lives in memory, so it goes with the processes.</summary>
    [Fact]
    public async Task AStoppedSandboxLosesItsWorkspace()
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        (await sandbox.RunAsync(Actor.Worker, "echo work > result.txt")).Required();

        await sandbox.StopAsync();
        (await trial.Gateway.Cli.RunAsync("sandbox", "start", sandbox.Name)).Required();

        Assert.Empty((await sandbox.RunAsync(Actor.Worker, "ls -A")).Required());
    }
}
