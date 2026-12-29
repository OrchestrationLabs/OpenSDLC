using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>Holds the saga's handler open on the first agent result, before the saga saves anything.</summary>
public sealed class HangingWorkflowStore(PostgresWorkflowStore store) : IWorkflowStore
{
    private int _reads;

    public Task PublishAsync(Workflow workflow, CancellationToken cancellation) =>
        store.PublishAsync(workflow, cancellation);

    public async Task<Workflow> ReadAsync(int version, CancellationToken cancellation)
    {
        // The first read starts the run.
        if (Interlocked.Increment(ref _reads) > 1)
        {
            Console.WriteLine(TrialFaults.Holding);
            await Task.Delay(Timeout.Infinite, cancellation);
        }

        return await store.ReadAsync(version, cancellation);
    }
}
