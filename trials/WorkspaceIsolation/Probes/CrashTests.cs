using System.Diagnostics;
using System.Globalization;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;
using Installation = OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell.Installation;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 6. Crash the gateway, and the .NET process that controls it.</summary>
public sealed class CrashTests(ITestOutputHelper output)
{
    /// <summary>Names the file in which the second .NET process reports what it started.</summary>
    private const string ReportVariable = "OPENSDLC_TRIAL_REPORT";

    private const string Work = "while :; do :; done";
    private static readonly TimeSpan LongestGrace = TimeSpan.FromSeconds(90);

    /// <summary>More processor time than a process uses that only waits, in clock ticks.</summary>
    private const int BusyTicks = 20;

    [Fact]
    public async Task AfterAGatewayCrashTheWorkFreezesAndEndsAfterAMinute()
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        using var worker = sandbox.Start(Actor.Worker, Work);
        using var child = sandbox.Start(Actor.Child, Work);
        await Wait.UntilAsync("both work", async () => (await BusyProcessesAsync(sandbox)).Count == 2);
        var busy = await BusyProcessesAsync(sandbox);

        trial.Gateway.Process.Crash();
        var watch = Stopwatch.StartNew();
        await Wait.UntilAsync("both are frozen", () => busy.All(one => one.IsFrozen));
        output.WriteLine($"Frozen after {watch.ElapsedMilliseconds} ms");
        var used = busy.Sum(one => one.ProcessorTicks);
        await Wait.ForAsync(TimeSpan.FromSeconds(5));
        Assert.True(busy.All(one => one.IsFrozen));
        Assert.Equal(used, busy.Sum(one => one.ProcessorTicks));

        await WaitForTheEndAsync(() => Task.FromResult(!busy.Any(one => one.IsAlive)));
        output.WriteLine($"Work ended after {watch.Elapsed.TotalSeconds:0.0} s");
        await WaitForTheEndAsync(async () => (await sandbox.ProcessesAsync()).All(one => one.Command.Contains(Installation.SandboxProgram, StringComparison.Ordinal)));
        output.WriteLine($"Only OpenShell's own process left after {watch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>OpenShell does not notice that nobody controls the work any more.</summary>
    [Fact]
    public async Task AfterAControllerCrashTheWorkGoesOnUntilANewControllerStopsIt()
    {
        Installation.SkipUnlessSupported();
        var report = Path.GetTempFileName();
        using var controller = StartController(report);

        try
        {
            await Wait.UntilAsync("the controller reports", () => new FileInfo(report).Length > 0);
            await AssertWorkOutlivesAsync(controller, await File.ReadAllLinesAsync(report, TestContext.Current.CancellationToken));
        }
        finally
        {
            if (!controller.HasExited)
            {
                controller.Kill(entireProcessTree: true);
            }

            File.Delete(report);
        }
    }

    /// <summary>Runs in the second .NET process. It starts work and waits until it is killed.</summary>
    [Fact(Explicit = true)]
    public async Task ControllerThatWaitsForItsCrash()
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        using var command = sandbox.Start(Actor.Worker, Work);
        await Wait.UntilAsync("the worker works", async () => (await BusyProcessesAsync(sandbox)).Count == 1);
        string[] report = [trial.Host.Root, $"{trial.Gateway.Process.Id}", sandbox.Name];
        await File.WriteAllLinesAsync(Environment.GetEnvironmentVariable(ReportVariable)!, report, TestContext.Current.CancellationToken);
        await Wait.ForAsync(Timeout.InfiniteTimeSpan);
    }

    /// <summary>Kills the controller, then takes its gateway and sandbox over. Leaves neither behind.</summary>
    private static async Task AssertWorkOutlivesAsync(Process controller, string[] report)
    {
        var (root, gateway) = (report[0], new HostProcess(int.Parse(report[1], CultureInfo.InvariantCulture), Installation.GatewayProgram));
        var cli = new OpenShellCli(IsolationTrial.GatewayFolder(root), OpenShellCli.UnusedPort);
        var sandbox = new Sandbox(cli, report[2]);

        try
        {
            var worker = Assert.Single(await BusyProcessesAsync(sandbox));
            controller.Kill();
            await controller.WaitForExitAsync(TestContext.Current.CancellationToken);
            var used = worker.ProcessorTicks;
            await Wait.ForAsync(TimeSpan.FromSeconds(5));
            Assert.True(gateway.IsAlive && worker.IsAlive && worker.ProcessorTicks > used);
            Assert.Contains(sandbox.Name, (await cli.RunAsync("sandbox", "list")).Required(), StringComparison.Ordinal);

            await sandbox.DeleteAsync();
            await Wait.UntilAsync("the worker ended", () => !worker.IsAlive);
        }
        finally
        {
            await sandbox.RemoveContainersAsync();

            if (gateway.IsAlive)
            {
                gateway.Crash();
            }

            Directory.Delete(root, recursive: true);
        }
    }

    private static Process StartController(string report)
    {
        string[] onlyTheController = ["-explicit", "only", "-method", $"*.{nameof(ControllerThatWaitsForItsCrash)}"];
        var start = new ProcessStartInfo(Environment.ProcessPath!, onlyTheController) { RedirectStandardOutput = true };
        start.Environment[ReportVariable] = report;
        return Process.Start(start)!;
    }

    /// <summary>The processes that run the endless loop. Their parents only wait for them.</summary>
    private static async Task<IReadOnlyList<HostProcess>> BusyProcessesAsync(Sandbox sandbox) =>
        [.. (await sandbox.ProcessesAsync()).Where(one => one.Command.Contains(Work, StringComparison.Ordinal) && one.ProcessorTicks > BusyTicks)];

    private static async Task WaitForTheEndAsync(Func<Task<bool>> ended)
    {
        var watch = Stopwatch.StartNew();

        while (!await ended())
        {
            Assert.True(watch.Elapsed < LongestGrace, "The work did not end.");
            await Wait.ForAsync(TimeSpan.FromMilliseconds(100));
        }
    }
}
