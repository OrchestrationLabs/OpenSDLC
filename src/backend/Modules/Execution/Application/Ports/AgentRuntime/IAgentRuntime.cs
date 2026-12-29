using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>Runs assignments on an agent. The offline agent and every live runtime implement it.</summary>
internal interface IAgentRuntime
{
    /// <summary>Starts the work once. Repeating the same assignment starts nothing new.</summary>
    Task StartAsync(AgentAssignment assignment, CancellationToken cancellation);

    /// <summary>
    /// Returns every event of started work from the first one, then each new one until the work ends.
    /// The token stops the reading, not the work.
    /// </summary>
    IAsyncEnumerable<AgentEvent> ReadEventsAsync(OperationId operation, CancellationToken cancellation);

    /// <summary>
    /// Answers an open question once. A repeated answer changes nothing, because a caller repeats it when
    /// the reply was lost. An answer that matches no question changes nothing either.
    /// </summary>
    Task<AnswerOutcome> AnswerAsync(AgentAnswer answer, CancellationToken cancellation);

    /// <summary>Asks the agent to stop, and says whether it did.</summary>
    Task<CancelOutcome> CancelAsync(OperationId operation, CancellationToken cancellation);
}
