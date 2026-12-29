using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>
/// Makes the first two agent results meet inside the saga's handler, so that both have loaded the same saga
/// before either saves it.
/// </summary>
public sealed class MeetingWorkflowStore(PostgresWorkflowStore store) : IWorkflowStore
{
    private readonly TaskCompletionSource _met = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _reads;

    /// <summary>How often the saga read its workflow. A conflict makes one handler read it again.</summary>
    public int Reads => _reads;

    public bool HaveMet => _met.Task.IsCompleted;

    public Task PublishAsync(Workflow workflow, CancellationToken cancellation) =>
        store.PublishAsync(workflow, cancellation);

    public async Task<Workflow> ReadAsync(int version, CancellationToken cancellation)
    {
        // The first read starts the run. The next two are the agent results.
        var read = Interlocked.Increment(ref _reads);

        if (read == 3)
        {
            _met.SetResult();
        }

        if (read == 2)
        {
            await _met.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellation);
        }

        return await store.ReadAsync(version, cancellation);
    }
}
