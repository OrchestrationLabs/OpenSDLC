using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.Ports;

/// <summary>Keeps runs and tells followers about new entries. Infrastructure implements it.</summary>
internal interface IRunStore
{
    /// <summary>Adds the run unless its id is taken or no more runs fit.</summary>
    Task<AddRunOutcome> AddAsync(Run run, CancellationToken cancellation);

    /// <summary>Lets one caller at a time read or change the run. Returns null when no run has this id.</summary>
    Task<TResult?> UseAsync<TResult>(RunId id, Func<Run, TResult> use, CancellationToken cancellation)
        where TResult : class;

    /// <summary>Returns the entries after the given sequence, then each new one until the run is removed. Returns null when no run has this id.</summary>
    Task<IAsyncEnumerable<ThreadEntry>?> FollowAsync(RunId id, int after, CancellationToken cancellation);

    /// <summary>Decides on the run and, when that gives a value, forgets it and ends its followers. Nothing comes in between. Returns null for an unknown run.</summary>
    Task<Result<TValue, TRefusal>?> RemoveAsync<TValue, TRefusal>(
        RunId id, Func<Run, Result<TValue, TRefusal>> decide, CancellationToken cancellation)
        where TValue : class
        where TRefusal : struct, Enum;
}
