using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;

/// <summary>Asks for a patch that follows an approved plan.</summary>
internal sealed record PatchAssignment(OperationId Operation, string Objective, ApprovedPlan Plan)
    : AgentAssignment(Operation, Objective);
