using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Does the work and then holds its handler open, so that the process dies before the result is sent.</summary>
public sealed class HangingAfterWorkAgent(AgentLedger ledger, RemoteWork remote) : IAgent
{
    public async Task<string?> WorkAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await ledger.RecordAsync(assignment, cancellation);
        await remote.DoOnceAsync(assignment, cancellation);
        Console.WriteLine(TrialFaults.Holding);
        await Task.Delay(Timeout.Infinite, cancellation);
        return null;
    }
}
