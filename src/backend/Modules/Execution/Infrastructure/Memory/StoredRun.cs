using System.Runtime.CompilerServices;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;

namespace OpenSDLC.Modules.Execution.Infrastructure.Memory;

/// <summary>Guards one run and wakes its followers when it has a new entry or is removed.</summary>
internal sealed class StoredRun(Run run)
{
    private readonly Lock _gate = new();
    private TaskCompletionSource _changed = NewSignal();
    private bool _isClosed;

    public TResult Use<TResult>(Func<Run, TResult> use)
    {
        lock (_gate)
        {
            var known = run.Thread.Count;
            var result = use(run);

            if (run.Thread.Count > known)
            {
                WakeFollowers();
            }

            return result;
        }
    }

    /// <summary>Ends every follower once it has read the entries that are there.</summary>
    public void Close()
    {
        lock (_gate)
        {
            _isClosed = true;
            WakeFollowers();
        }
    }

    public async IAsyncEnumerable<ThreadEntry> FollowAsync(
        int after, [EnumeratorCancellation] CancellationToken cancellation)
    {
        for (var read = Math.Max(after, 0); ;)
        {
            var (entries, changed) = Snapshot(read);

            foreach (var entry in entries)
            {
                cancellation.ThrowIfCancellationRequested();
                yield return entry;
            }

            if (changed is null)
            {
                yield break;
            }

            read += entries.Count;
            await changed.WaitAsync(cancellation);
        }
    }

    /// <summary>Returns the entries and the signal for more of them, or no signal when none can follow.</summary>
    private (IReadOnlyList<ThreadEntry> Entries, Task? Changed) Snapshot(int after)
    {
        lock (_gate)
        {
            return ([.. run.Thread.Skip(after)], _isClosed ? null : _changed.Task);
        }
    }

    /// <summary>Only the holder of the gate may call it.</summary>
    private void WakeFollowers()
    {
        _changed.SetResult();
        _changed = NewSignal();
    }

    private static TaskCompletionSource NewSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
