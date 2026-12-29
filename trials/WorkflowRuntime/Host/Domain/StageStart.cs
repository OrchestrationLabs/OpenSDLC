namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>Tells the caller to start this many agents and one timeout for a new attempt at a column.</summary>
public sealed record StageStart(string Column, Guid Attempt, int Agents, TimeSpan Timeout);
