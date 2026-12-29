using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Lets the run start and then fails the saga's handler on every agent result.</summary>
public sealed class FailingWorkflowStore(PostgresWorkflowStore store) : IWorkflowStore
{
    private int _reads;

    public Task PublishAsync(Workflow workflow, CancellationToken cancellation) =>
        store.PublishAsync(workflow, cancellation);

    public Task<Workflow> ReadAsync(int version, CancellationToken cancellation) =>
        Interlocked.Increment(ref _reads) == 1
            ? store.ReadAsync(version, cancellation)
            : throw new DependencyUnavailableException();
}
