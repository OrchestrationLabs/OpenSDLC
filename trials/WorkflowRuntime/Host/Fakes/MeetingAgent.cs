using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Holds the first deliveries until all of them arrived, and then lets them work at the same moment.</summary>
public sealed class MeetingAgent(AgentLedger ledger, RemoteWork remote) : IAgent
{
    public const int Deliveries = 8;

    private readonly TaskCompletionSource _met = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _arrived;

    public async Task<string?> WorkAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await ledger.RecordAsync(assignment, cancellation);

        if (Interlocked.Increment(ref _arrived) == Deliveries)
        {
            _met.SetResult();
        }

        await _met.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellation);
        await remote.DoOnceAsync(assignment, cancellation);
        return $"{assignment.Column} by agent {assignment.Agent}";
    }
}
