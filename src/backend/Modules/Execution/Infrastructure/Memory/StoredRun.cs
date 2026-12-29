using System.Runtime.CompilerServices;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;

namespace OpenSDLC.Modules.Execution.Infrastructure.Memory;

/// <summary>Guards one run and wakes its followers when it has a new entry.</summary>
internal sealed class StoredRun(Run run)
{
    private readonly Lock _gate = new();
    private TaskCompletionSource _grown = NewSignal();

    public TResult Use<TResult>(Func<Run, TResult> use)
    {
        lock (_gate)
        {
            var known = run.Thread.Count;
            var result = use(run);

            if (run.Thread.Count > known)
            {
                _grown.SetResult();
                _grown = NewSignal();
            }

            return result;
        }
    }

    public async IAsyncEnumerable<ThreadEntry> FollowAsync(
        int after, [EnumeratorCancellation] CancellationToken cancellation)
    {
        for (var read = Math.Max(after, 0); ;)
        {
            var (entries, grown) = Snapshot(read);

            foreach (var entry in entries)
            {
                cancellation.ThrowIfCancellationRequested();
                yield return entry;
            }

            read += entries.Count;
            await grown.WaitAsync(cancellation);
        }
    }

    private (IReadOnlyList<ThreadEntry> Entries, Task Grown) Snapshot(int after)
    {
        lock (_gate)
        {
            return ([.. run.Thread.Skip(after)], _grown.Task);
        }
    }

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
