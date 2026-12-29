using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;

/// <summary>The work of one attempt.</summary>
internal abstract record AgentAssignment(OperationId Operation, string Objective);
