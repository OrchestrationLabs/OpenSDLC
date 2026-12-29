using OpenSDLC.Modules.Execution.Application.DeliverAnswer;
using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application;

/// <summary>Starts runs and carries messages between a person and the agent.</summary>
internal sealed class ExecutionApi(
    IRunStore runs, IAgentDispatcher dispatcher, IAgentRuntime runtime, TimeProvider clock) : IExecutionApi
{
    public int MaxTextLength => HumanText.MaxLength;

    public async Task<StartRunResult> StartAsync(RunId id, string? objective, CancellationToken cancellation)
    {
        if (HumanText.From(objective) is not { } allowed)
        {
            return StartRunResult.Refused(StartRunRefusal.ObjectiveNotAllowed);
        }

        var stage = new StageDetails(new StageRunId(Guid.CreateVersion7()), StageName.Planning);
        var run = new Run(id, allowed, stage, new OperationId(Guid.CreateVersion7()));

        switch (await runs.AddAsync(run, cancellation))
        {
            case AddRunOutcome.Full:
                return StartRunResult.Refused(StartRunRefusal.TooManyRuns);
            case AddRunOutcome.AlreadyThere:
                return await RepeatAsync(run, cancellation);
            default:
                dispatcher.Dispatch(id, new PlanAssignment(run.Operation, allowed.Value));
                return StartRunResult.Started(Describe(run));
        }
    }

    public Task<RunDetails?> FindAsync(RunId id, CancellationToken cancellation) =>
        runs.UseAsync(id, Describe, cancellation);

    public Task<IAsyncEnumerable<ThreadEntry>?> FollowAsync(RunId id, int after, CancellationToken cancellation) =>
        runs.FollowAsync(id, after, cancellation);

    public async Task<SendMessageResult> SendAsync(SendMessage message, CancellationToken cancellation)
    {
        if (HumanText.From(message.Text) is not { } text)
        {
            return SendMessageResult.Refused(SendMessageRefusal.TextNotAllowed);
        }

        var allowed = new HumanMessage(message.Id, message.Stage, message.Question, text);
        var delivery = await runs.UseAsync(
            message.Run, run => new AnswerDelivery(run.Send(allowed, clock.GetUtcNow()), run.Operation), cancellation);

        if (delivery is null)
        {
            return SendMessageResult.Refused(SendMessageRefusal.UnknownStage);
        }

        if (delivery.Result.Entry is AnswerEntry answer)
        {
            await DeliverAsync(new AgentAnswer(delivery.Operation, answer.Question, answer.Text));
        }

        return delivery.Result;
    }

    private static RunDetails Describe(Run run) => new(run.Id, run.Objective.Value, run.Stage);

    private async Task<StartRunResult> RepeatAsync(Run repeated, CancellationToken cancellation)
    {
        var first = await FindAsync(repeated.Id, cancellation);

        return first is not null && first.Objective.Equals(repeated.Objective.Value, StringComparison.Ordinal)
            ? StartRunResult.Started(first)
            : StartRunResult.Refused(StartRunRefusal.IdAlreadyUsed);
    }

    /// <summary>A stored answer always reaches the agent, even when the person's request ends early.</summary>
    private async Task DeliverAsync(AgentAnswer answer)
    {
        var outcome = await runtime.AnswerAsync(answer, CancellationToken.None);

        if (outcome is AnswerOutcome.NoOpenQuestion)
        {
            throw new InvalidOperationException($"{answer.Operation} does not wait for {answer.Question}.");
        }
    }
}
