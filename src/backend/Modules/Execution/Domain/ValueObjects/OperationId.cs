namespace OpenSDLC.Modules.Execution.Domain.ValueObjects;

/// <summary>Identifies one attempt at an assignment. A repeated delivery keeps it and a new attempt gets a new one.</summary>
internal readonly record struct OperationId(Guid Value);
