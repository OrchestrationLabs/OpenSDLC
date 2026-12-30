using OpenSDLC.Trials.WorkflowRuntime.Domain;

namespace OpenSDLC.Trials.WorkflowRuntime.Workflows;

/// <summary>Keeps every published workflow version. A version never changes.</summary>
public interface IWorkflowStore
{
    Task PublishAsync(Workflow workflow, CancellationToken cancellation);

    Task<Workflow> ReadAsync(int version, CancellationToken cancellation);
}
