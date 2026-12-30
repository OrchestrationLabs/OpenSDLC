using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Takes an assignment and holds its handler open before it does any work.</summary>
public sealed class HangingAgent(AgentLedger ledger) : IAgent
{
    public async Task<string?> WorkAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await ledger.RecordAsync(assignment, cancellation);
        Console.WriteLine(TrialFaults.Holding);
        await Task.Delay(Timeout.Infinite, cancellation);
        return null;
    }
}
