namespace OpenSDLC.Modules.Execution.Contracts.Runs;

/// <summary>One visit to a stage.</summary>
public sealed record StageDetails(StageRunId Id, StageName Name);
