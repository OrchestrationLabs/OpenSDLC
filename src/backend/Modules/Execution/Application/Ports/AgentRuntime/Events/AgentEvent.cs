using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;

/// <summary>One step an agent reports. The sequence starts at 1 and has no gaps within an operation.</summary>
internal abstract record AgentEvent(OperationId Operation, int Sequence, bool IsSimulated)
{
    /// <summary>True for the last event of an operation.</summary>
    public virtual bool EndsWork => false;
}
