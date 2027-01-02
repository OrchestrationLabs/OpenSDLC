using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Support.Fakes;

/// <summary>Shows the answers and cancellations it received. It completes a plan at once, or fails when it is told to.</summary>
internal sealed class FakeAgentRuntime : IAgentRuntime
{
    /// <summary>The text of every failure. It stands for what a provider sent back.</summary>
    public const string FailureText = "The provider replied with private text.";

    public List<AgentAnswer> Answers { get; } = [];

    public List<OperationId> Cancelled { get; } = [];

    public string Plan { get; set; } = "plan";

    public bool FailsToStart { get; set; }

    /// <summary>Its events end without saying that the work is complete.</summary>
    public bool EndsEarly { get; set; }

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
        EndsEarly
            ? AsyncEnumerable.Empty<AgentEvent>()
            : new AgentEvent[]
            {
                new PlanProposed(operation, Sequence: 1, IsSimulated: true, Revision: 1, Plan),
                new WorkCompleted(operation, Sequence: 2, IsSimulated: true),
            }.ToAsyncEnumerable();

    public Task<CancelOutcome> CancelAsync(OperationId operation, CancellationToken cancellation)
    {
        Cancelled.Add(operation);
        return Task.FromResult(CancelOutcome.Stopped);
    }
}
