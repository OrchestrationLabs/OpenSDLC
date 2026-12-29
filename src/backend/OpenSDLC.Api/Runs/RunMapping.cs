using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Api.Runs;

/// <summary>Turns a run and its stage into their responses.</summary>
internal static class RunMapping
{
    public static RunResponse ToResponse(this RunDetails run) =>
        new(run.Id.Value, run.Objective, run.Stage.ToResponse());

    public static StageResponse ToResponse(this StageDetails stage) => new(stage.Id.Value, stage.Name.ToString());
}
