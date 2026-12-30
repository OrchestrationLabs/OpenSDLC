namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>One line of a run's history.</summary>
public sealed record RunEvent(RunEventKind Kind, string Column, Guid Attempt, string? Detail, DateTimeOffset Time);
