using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.IntegrationTests.Support.Fakes;

/// <summary>Every run has the given conversation, which then ends. It does nothing else.</summary>
internal sealed class FakeConversation(params ThreadEntry[] entries) : IExecutionApi
{
    public int MaxTextLength => throw new NotSupportedException();

    public Task<IAsyncEnumerable<ThreadEntry>?> FollowAsync(RunId id, int after, CancellationToken cancellation) =>
        Task.FromResult<IAsyncEnumerable<ThreadEntry>?>(entries.ToAsyncEnumerable());

    public Task<Result<RunDetails, StartRunRefusal>> StartAsync(
        RunId id, string? objective, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<RunDetails?> FindAsync(RunId id, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<Result<ThreadEntry, SendMessageRefusal>> SendAsync(
        SendMessage message, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<Result<RunDetails, ApprovePlanRefusal>> ApproveAsync(
        PlanApproval approval, CancellationToken cancellation) => throw new NotSupportedException();

    public Task<Result<RunDetails, RemoveRunRefusal>> RemoveAsync(RunId id, CancellationToken cancellation) =>
        throw new NotSupportedException();
}
