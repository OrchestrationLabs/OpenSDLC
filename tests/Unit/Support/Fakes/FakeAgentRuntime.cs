using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Support.Fakes;

/// <summary>Shows the answers it received. It fails to start or fails the next answer when it is told to.</summary>
internal sealed class FakeAgentRuntime : IAgentRuntime
{
    /// <summary>The text of every failure. It stands for what a provider sent back.</summary>
    public const string FailureText = "The provider replied with private text.";

    public List<AgentAnswer> Answers { get; } = [];

    public bool FailsToStart { get; set; }

    public bool FailsNextAnswer { get; set; }

    public Task<AnswerOutcome> AnswerAsync(AgentAnswer answer, CancellationToken cancellation)
    {
        if (FailsNextAnswer)
        {
            FailsNextAnswer = false;
            throw new HttpRequestException(FailureText);
        }

        Answers.Add(answer);
        return Task.FromResult(AnswerOutcome.Accepted);
    }

    public Task StartAsync(AgentAssignment assignment, CancellationToken cancellation) =>
        FailsToStart ? throw new HttpRequestException(FailureText) : Task.CompletedTask;

    public IAsyncEnumerable<AgentEvent> ReadEventsAsync(OperationId operation, CancellationToken cancellation) =>
        AsyncEnumerable.Empty<AgentEvent>();

    public Task<CancelOutcome> CancelAsync(OperationId operation, CancellationToken cancellation) =>
        Task.FromResult(CancelOutcome.UnknownOperation);
}
