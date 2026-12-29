using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;

/// <summary>The agent proposes a plan. A higher revision replaces a lower one.</summary>
internal sealed record PlanProposed(OperationId Operation, int Sequence, bool IsSimulated, int Revision, string Text)
    : AgentEvent(Operation, Sequence, IsSimulated);
