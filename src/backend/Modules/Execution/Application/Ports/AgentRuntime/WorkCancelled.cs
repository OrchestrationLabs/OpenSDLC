using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>The agent stopped on request.</summary>
internal sealed record WorkCancelled(OperationId Operation, int Sequence, bool IsSimulated)
    : AgentEvent(Operation, Sequence, IsSimulated)
{
    public override bool EndsWork => true;
}
