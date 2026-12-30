using OpenSDLC.Modules.Execution.Application.ApprovePlan;
using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.ReceiveMessage;
using OpenSDLC.Modules.Execution.Application.RemoveRun;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application;

/// <summary>Starts runs, shows them and passes on what a person sends, approves or removes.</summary>
internal sealed class ExecutionApi(
    IRunStore runs, IAgentDispatcher dispatcher, MessageReceiver messages, PlanApprover approver, RunRemover remover)
    : IExecutionApi
{
    public int MaxTextLength => HumanText.MaxLength;

    public async Task<Result<RunDetails, StartRunRefusal>> StartAsync(RunId id, string? objective, CancellationToken cancellation)
    {
        if (HumanText.From(objective) is not { } allowed)
        {
            return StartRunRefusal.ObjectiveNotAllowed;
        }

        var stage = new StageDetails(new StageRunId(Guid.CreateVersion7()), StageName.Planning);
        var run = new Run(id, allowed, stage, new OperationId(Guid.CreateVersion7()));

        switch (await runs.AddAsync(run, cancellation))
        {
            case AddRunOutcome.Full:
                return StartRunRefusal.TooManyRuns;
            case AddRunOutcome.AlreadyThere:
                return await RepeatAsync(run, cancellation);
            default:
                dispatcher.Dispatch(id, new PlanAssignment(run.Operation, allowed.Value));
                return run.Describe();
        }
    }

    public Task<RunDetails?> FindAsync(RunId id, CancellationToken cancellation) =>
        runs.UseAsync(id, run => run.Describe(), cancellation);

    public Task<IAsyncEnumerable<ThreadEntry>?> FollowAsync(RunId id, int after, CancellationToken cancellation) =>
        runs.FollowAsync(id, after, cancellation);

    public Task<Result<ThreadEntry, SendMessageRefusal>> SendAsync(SendMessage message, CancellationToken cancellation) =>
        messages.ReceiveAsync(message, cancellation);

    public Task<Result<RunDetails, ApprovePlanRefusal>> ApproveAsync(PlanApproval approval, CancellationToken cancellation) =>
        approver.ApproveAsync(approval, cancellation);

    public Task<Result<RunDetails, RemoveRunRefusal>> RemoveAsync(RunId id, CancellationToken cancellation) =>
        remover.RemoveAsync(id, cancellation);

    private async Task<Result<RunDetails, StartRunRefusal>> RepeatAsync(Run repeated, CancellationToken cancellation)
    {
        var first = await FindAsync(repeated.Id, cancellation);

        return first is not null && first.Objective.Equals(repeated.Objective.Value, StringComparison.Ordinal)
            ? first
            : StartRunRefusal.IdAlreadyUsed;
    }
}
