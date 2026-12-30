using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Does the work and finishes every assignment at once.</summary>
public sealed class PromptAgent(AgentLedger ledger, RemoteWork remote) : IAgent
{
    public async Task<string?> WorkAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await ledger.RecordAsync(assignment, cancellation);
        await remote.DoOnceAsync(assignment, cancellation);
        return $"{assignment.Column} by agent {assignment.Agent}";
    }
}
