using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;

namespace OpenSDLC.Trials.WorkflowRuntime.Agents;

/// <summary>Passes an assignment that the run still needs to the agent and sends the result back.</summary>
public static class StartAssignmentHandler
{
    public static async Task<AssignmentCompleted?> HandleAsync(
        StartAssignment assignment, RunReader runs, IAgent agent, CancellationToken cancellation)
    {
        var run = await runs.FindAsync(assignment.RunId, cancellation);

        if (run?.Needs(assignment.Attempt, assignment.Agent) is not true)
        {
            return null;
        }

        return await agent.WorkAsync(assignment, cancellation) is { } result
            ? new AssignmentCompleted(assignment.RunId, assignment.Attempt, assignment.Agent, result)
            : null;
    }
}
