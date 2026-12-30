namespace OpenSDLC.Modules.Execution.Contracts.Approvals;

/// <summary>Identifies the person who made a decision. The host takes it from the signed-in session.</summary>
public readonly record struct OperatorId(string Value);
