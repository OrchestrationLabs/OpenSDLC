using System.Collections.Concurrent;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Integrations.OfflineAgent;

/// <summary>Plays a fixed script in memory. It calls no model, opens no connection and writes no file.</summary>
internal sealed class OfflineAgentRuntime : IAgentRuntime
{
    private readonly ConcurrentDictionary<OperationId, OfflineSession> _sessions = new();

    public Task StartAsync(AgentAssignment assignment, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var session = _sessions.GetOrAdd(assignment.Operation, _ => new OfflineSession(assignment));

        return session.Assignment == assignment
            ? Task.CompletedTask
            : throw new InvalidOperationException($"{assignment.Operation} already runs another assignment.");
    }

    public IAsyncEnumerable<AgentEvent> ReadEventsAsync(OperationId operation, CancellationToken cancellation) =>
        _sessions.TryGetValue(operation, out var session)
            ? session.ReadEventsAsync(cancellation)
            : throw new InvalidOperationException($"{operation} was not started.");

    public Task<AnswerOutcome> AnswerAsync(AgentAnswer answer, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();

        return Task.FromResult(_sessions.TryGetValue(answer.Operation, out var session)
            ? session.Answer(answer)
            : AnswerOutcome.NoOpenQuestion);
    }

    public Task<CancelOutcome> CancelAsync(OperationId operation, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();

        return Task.FromResult(_sessions.TryGetValue(operation, out var session)
            ? session.Cancel()
            : CancelOutcome.UnknownOperation);
    }
}
