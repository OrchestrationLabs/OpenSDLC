using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Contracts;

/// <summary>The module's entry point. The host starts runs and follows their conversation through it.</summary>
public interface IExecutionApi
{
    /// <summary>The longest objective or message a person may write.</summary>
    int MaxTextLength { get; }

    /// <summary>Starts a run on its first stage. Repeating the same start returns the same run.</summary>
    Task<Result<RunDetails, StartRunRefusal>> StartAsync(RunId id, string? objective, CancellationToken cancellation);

    /// <summary>Returns the run, or null when none has this id.</summary>
    Task<RunDetails?> FindAsync(RunId id, CancellationToken cancellation);

    /// <summary>
    /// Returns every entry after the given sequence, then each new one until the token stops it or the run is removed.
    /// Returns null when no run has this id.
    /// </summary>
    Task<IAsyncEnumerable<ThreadEntry>?> FollowAsync(RunId id, int after, CancellationToken cancellation);

    /// <summary>Stores a message and hands an answer to the agent. Repeating the same message stores it once.</summary>
    Task<Result<ThreadEntry, SendMessageRefusal>> SendAsync(SendMessage message, CancellationToken cancellation);

    /// <summary>Approves the plan that waits and starts the next stage. Repeating the same approval starts nothing new.</summary>
    Task<Result<RunDetails, ApprovePlanRefusal>> ApproveAsync(PlanApproval approval, CancellationToken cancellation);

    /// <summary>Removes a finished run and returns it as it was. Whoever follows its conversation reaches the end.</summary>
    Task<Result<RunDetails, RemoveRunRefusal>> RemoveAsync(RunId id, CancellationToken cancellation);
}
