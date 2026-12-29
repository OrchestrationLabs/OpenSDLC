using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Api.Runs;

/// <summary>A run and the stage it is in.</summary>
public sealed record RunResponse(Guid Id, string Objective, StageResponse Stage)
{
    internal static RunResponse From(RunDetails run) => new(run.Id.Value, run.Objective, StageResponse.From(run.Stage));
}
