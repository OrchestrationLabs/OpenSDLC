using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;

/// <summary>Asks for a plan. It never returns a patch.</summary>
internal sealed record PlanAssignment(OperationId Operation, string Objective)
    : AgentAssignment(Operation, Objective);
