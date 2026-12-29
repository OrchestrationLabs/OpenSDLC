namespace OpenSDLC.Modules.Execution.Contracts.Runs;

/// <summary>Identifies a run. The caller chooses it, so a repeated start finds the same run.</summary>
public readonly record struct RunId(Guid Value);
