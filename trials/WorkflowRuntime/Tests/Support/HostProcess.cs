using System.Diagnostics;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

/// <summary>A host in a process of its own, which a test can kill without any shutdown.</summary>
internal sealed class HostProcess : IDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(60);

    private readonly Process _process;

    private HostProcess(Process process) => _process = process;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    /// <summary>Starts a host that plays the fault and starts the run.</summary>
    public static HostProcess Start(TrialDatabase database, string fault, Guid run, bool ordered = false)
    {
        var start = new ProcessStartInfo("dotnet", [typeof(TrialHost).Assembly.Location, fault, run.ToString(), ordered.ToString()])
        {
            RedirectStandardOutput = true,
            Environment = { [TrialFaults.ConnectionVariable] = database.Connection },
        };
        return new HostProcess(Process.Start(start)!);
    }

    /// <summary>Waits until the fake holds a handler open.</summary>
    public async Task WaitUntilHoldingAsync()
    {
        using var patience = CancellationTokenSource.CreateLinkedTokenSource(Token);
        patience.CancelAfter(Patience);

        while (await _process.StandardOutput.ReadLineAsync(patience.Token) is { } line)
        {
            if (line == TrialFaults.Holding)
            {
                return;
            }
        }

        Assert.Fail("The host ended before the fake held a handler open.");
    }

    public async Task KillAsync()
    {
        _process.Kill();
        await _process.WaitForExitAsync(Token);
    }

    public void Dispose()
    {
        if (!_process.HasExited)
        {
            _process.Kill();
        }

        _process.Dispose();
    }
}
