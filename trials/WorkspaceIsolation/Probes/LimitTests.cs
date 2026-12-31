using System.Diagnostics;
using System.Globalization;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 4. Use more than the sandbox may.</summary>
public sealed class LimitTests(ITestOutputHelper output)
{
    private const int Killed = 137;

    /// <summary>Two busy processes for four seconds. Prints the processor time they got.</summary>
    private const string UseProcessors = """
        python3 -c '
        import os, time
        end = time.time() + 4
        child = os.fork()
        while time.time() < end: pass
        if child == 0: os._exit(0)
        os.wait()
        print(sum(os.times()[:4]))'
        """;

    private const string UseMemory = "python3 -c 'blocks = [bytearray(10_000_000) for _ in range(200)]; print(len(blocks))'";

    /// <summary>Starts sleeping processes until the kernel refuses. Prints how many it got.</summary>
    private const string UseProcesses = """
        python3 -c '
        import os, signal, time
        children = []
        try:
            while len(children) < 1000:
                child = os.fork()
                if child == 0:
                    time.sleep(60)
                    os._exit(0)
                children.append(child)
        except OSError: pass
        print(len(children))
        for child in children: os.kill(child, signal.SIGKILL)'
        """;

    /// <summary>Writes up to 400 MB into the folder. Prints how much fitted.</summary>
    private const string UseDisk = "head -c 400000000 /dev/urandom > \"$1/fill\" 2> /dev/null; stat -c %s \"$1/fill\"";

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task HalfAProcessorIsNotExceeded(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync(new SandboxRequest { Processors = "0.5" });

        var used = await WhileTheHostAnswersAsync(sandbox.RunAsync(actor, UseProcessors));

        output.WriteLine($"{used.Required().Trim()} processor seconds in 4 seconds");
        Assert.InRange(double.Parse(used.Output, CultureInfo.InvariantCulture), 1, 2.6);
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task TooMuchMemoryEndsTheProcess(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync(new SandboxRequest { Memory = "256Mi" });

        var used = await WhileTheHostAnswersAsync(sandbox.RunAsync(actor, UseMemory));

        Assert.Equal((Killed, ""), (used.ExitCode, used.Output));
        (await sandbox.RunAsync(actor, "true")).Required();
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task ProcessesStopAtTheLimit(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        var started = await WhileTheHostAnswersAsync(sandbox.RunAsync(actor, UseProcesses));

        output.WriteLine($"{started.Required().Trim()} processes with a limit of {GatewayFiles.ProcessLimit}");
        Assert.InRange(int.Parse(started.Output, CultureInfo.InvariantCulture), 1, GatewayFiles.ProcessLimit);
    }

    /// <summary>Without a sized mount the worker fills the disk of the host.</summary>
    [Theory]
    [InlineData(Actor.Worker, 64, GatewayFiles.Workspace, 64 * 1024 * 1024)]
    [InlineData(Actor.Child, 64, GatewayFiles.Workspace, 64 * 1024 * 1024)]
    [InlineData(Actor.Worker, 64, "/tmp", 64 * 1024 * 1024)]
    [InlineData(Actor.Child, 64, "/tmp", 64 * 1024 * 1024)]
    [InlineData(Actor.Worker, null, "/tmp", 400_000_000)]
    [InlineData(Actor.Child, null, "/tmp", 400_000_000)]
    public async Task OnlyASizedMountLimitsTheDisk(Actor actor, int? megabytes, string folder, long expected)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync(new SandboxRequest { DiskMegabytes = megabytes });

        var written = await WhileTheHostAnswersAsync(sandbox.RunAsync(actor, UseDisk, folder));

        Assert.Equal(expected, long.Parse(written.Required(), CultureInfo.InvariantCulture));
    }

    /// <summary>With sized mounts, the two mounts are the only places where the worker can write.</summary>
    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task NoOtherFolderIsWritable(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        var folders = await sandbox.RunAsync(actor, "for folder in $(find / -xdev -type d 2> /dev/null) /dev /dev/shm /dev/mqueue /run/lock; do touch \"$folder/probe\" 2> /dev/null && echo \"$folder\"; done; true");

        Assert.Empty(folders.Required());
    }

    /// <summary>Starts a small program on the host again and again until the work ends. Each start must be quick.</summary>
    private static async Task<CommandResult> WhileTheHostAnswersAsync(Task<CommandResult> work)
    {
        while (!work.IsCompleted)
        {
            var watch = Stopwatch.StartNew();
            (await HostCommand.RunAsync("true", [])).Required();
            Assert.True(watch.Elapsed < TimeSpan.FromSeconds(1), $"The host took {watch.Elapsed} to start a program.");
            await Wait.ForAsync(TimeSpan.FromMilliseconds(100));
        }

        return await work;
    }
}
