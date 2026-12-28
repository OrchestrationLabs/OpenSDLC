using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>The agent proposes a change as a unified diff. Nothing is applied.</summary>
internal sealed record PatchProposed(OperationId Operation, int Sequence, bool IsSimulated, string Patch)
    : AgentEvent(Operation, Sequence, IsSimulated);
