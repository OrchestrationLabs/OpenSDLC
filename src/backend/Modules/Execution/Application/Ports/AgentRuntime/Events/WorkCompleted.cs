using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;

/// <summary>The agent finished the assignment.</summary>
internal sealed record WorkCompleted(OperationId Operation, int Sequence, bool IsSimulated)
    : AgentEvent(Operation, Sequence, IsSimulated)
{
    public override bool EndsWork => true;
}
