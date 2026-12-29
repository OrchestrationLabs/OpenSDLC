namespace OpenSDLC.Modules.Execution.Contracts.Runs;

/// <summary>A run and the stage it is in.</summary>
public sealed record RunDetails(RunId Id, string Objective, StageDetails Stage);
