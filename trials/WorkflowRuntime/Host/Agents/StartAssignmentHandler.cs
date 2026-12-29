using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Agents;

/// <summary>Passes an assignment to the agent and sends its result back to the run.</summary>
public static class StartAssignmentHandler
{
    public static async Task<AssignmentCompleted?> HandleAsync(
        StartAssignment assignment, IAgent agent, CancellationToken cancellation) =>
        await agent.WorkAsync(assignment, cancellation) is { } result
            ? new AssignmentCompleted(assignment.RunId, assignment.Attempt, assignment.Agent, result)
            : null;
}
