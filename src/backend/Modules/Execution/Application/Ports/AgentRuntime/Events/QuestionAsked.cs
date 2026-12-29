using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;

/// <summary>The agent waits for an answer to this question.</summary>
internal sealed record QuestionAsked(
    OperationId Operation, int Sequence, bool IsSimulated, QuestionId Question, string Prompt)
    : AgentEvent(Operation, Sequence, IsSimulated);
