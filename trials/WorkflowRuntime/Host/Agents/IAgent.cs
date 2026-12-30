using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Agents;

/// <summary>Works on one assignment. It returns null when no result will follow.</summary>
public interface IAgent
{
    Task<string?> WorkAsync(StartAssignment assignment, CancellationToken cancellation);
}
