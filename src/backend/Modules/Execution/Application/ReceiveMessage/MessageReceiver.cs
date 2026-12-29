using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.ReceiveMessage;

/// <summary>Stores a person's message and hands an answer to the agent that waits for it.</summary>
internal sealed class MessageReceiver(IRunStore runs, IAgentRuntime runtime, TimeProvider clock)
{
    public async Task<Result<ThreadEntry, SendMessageRefusal>> ReceiveAsync(SendMessage message, CancellationToken cancellation)
    {
        if (HumanText.From(message.Text) is not { } text)
        {
            return SendMessageRefusal.TextNotAllowed;
        }

        var allowed = new HumanMessage(message.Id, message.Stage, message.Question, text);
        var received = await runs.UseAsync(message.Run, run => Store(run, allowed), cancellation);

        if (received is null)
        {
            return SendMessageRefusal.UnknownStage;
        }

        if (received.Undelivered is { } answer)
        {
            await DeliverAsync(message.Run, answer);
        }

        return received.Result;
    }

    private ReceivedMessage Store(Run run, HumanMessage message)
    {
        var result = run.Send(message, clock.GetUtcNow());
        var undelivered = result.Value is AnswerEntry answer && run.AwaitsDelivery(answer.Question)
            ? new AgentAnswer(run.Operation, answer.Question, answer.Text)
            : null;

        return new ReceivedMessage(result, undelivered);
    }

    /// <summary>Finishes even when the person's request ends early. After a failure, a repeated message delivers again.</summary>
    private async Task DeliverAsync(RunId id, AgentAnswer answer)
    {
        var outcome = await AnswerAgentAsync(answer);

        if (outcome is AnswerOutcome.NoOpenQuestion)
        {
            throw new InvalidOperationException($"{answer.Operation} does not wait for {answer.Question}.");
        }

        await runs.UseAsync(
            id,
            run =>
            {
                run.MarkDelivered(answer.Question);
                return run;
            },
            CancellationToken.None);
    }

    /// <summary>Reports a failure by its type only, because its text can hold what the provider sent.</summary>
    private async Task<AnswerOutcome> AnswerAgentAsync(AgentAnswer answer)
    {
        try
        {
            return await runtime.AnswerAsync(answer, CancellationToken.None);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException($"The agent failed to take an answer with {exception.GetType().Name}.");
        }
    }
}
