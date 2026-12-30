using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Infrastructure.Memory;

/// <summary>Keeps the runs of the Phase 0 demo until they are removed or the application stops. It never drops one to make room.</summary>
internal sealed class InMemoryRunStore : IRunStore
{
    public const int Capacity = 100;

    private readonly Lock _gate = new();
    private readonly Dictionary<RunId, StoredRun> _runs = [];

    public Task<AddRunOutcome> AddAsync(Run run, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();

        lock (_gate)
        {
            if (_runs.ContainsKey(run.Id))
            {
                return Task.FromResult(AddRunOutcome.AlreadyThere);
            }

            if (_runs.Count >= Capacity)
            {
                return Task.FromResult(AddRunOutcome.Full);
            }

            _runs.Add(run.Id, new StoredRun(run));
            return Task.FromResult(AddRunOutcome.Added);
        }
    }

    public Task<TResult?> UseAsync<TResult>(RunId id, Func<Run, TResult> use, CancellationToken cancellation)
        where TResult : class
    {
        cancellation.ThrowIfCancellationRequested();

        return Task.FromResult(Find(id)?.Use(use));
    }

    public Task<IAsyncEnumerable<ThreadEntry>?> FollowAsync(RunId id, int after, CancellationToken cancellation) =>
        Task.FromResult(Find(id)?.FollowAsync(after, cancellation));

    public Task<Result<TValue, TRefusal>?> RemoveAsync<TValue, TRefusal>(
        RunId id, Func<Run, Result<TValue, TRefusal>> decide, CancellationToken cancellation)
        where TValue : class
        where TRefusal : struct, Enum
    {
        cancellation.ThrowIfCancellationRequested();

        lock (_gate)
        {
            var stored = _runs.GetValueOrDefault(id);
            var decided = stored?.Use(decide);

            if (decided?.Value is not null)
            {
                _runs.Remove(id);
                stored!.Close();
            }

            return Task.FromResult(decided);
        }
    }

    private StoredRun? Find(RunId id)
    {
        lock (_gate)
        {
            return _runs.GetValueOrDefault(id);
        }
    }
}
