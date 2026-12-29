using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Fails every delivery of every assignment.</summary>
public sealed class FailingAgent(AgentLedger ledger) : IAgent
{
    public async Task<string?> WorkAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await ledger.RecordAsync(assignment, cancellation);
        throw new DependencyUnavailableException();
    }
}
