using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Counts how often the saga reads its workflow. A handler that is retried reads it again.</summary>
public sealed class CountingWorkflowStore(PostgresWorkflowStore store) : IWorkflowStore
{
    private int _reads;

    public int Reads => _reads;

    public Task PublishAsync(Workflow workflow, CancellationToken cancellation) =>
        store.PublishAsync(workflow, cancellation);

    public Task<Workflow> ReadAsync(int version, CancellationToken cancellation)
    {
        Interlocked.Increment(ref _reads);
        return store.ReadAsync(version, cancellation);
    }
}
