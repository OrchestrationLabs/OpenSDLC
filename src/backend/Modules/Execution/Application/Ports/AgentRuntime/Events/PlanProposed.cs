using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;

/// <summary>The agent proposes a plan. Its revision is higher than the last one, from 1, and replaces it.</summary>
internal sealed record PlanProposed(OperationId Operation, int Sequence, bool IsSimulated, int Revision, string Text)
    : AgentEvent(Operation, Sequence, IsSimulated);
