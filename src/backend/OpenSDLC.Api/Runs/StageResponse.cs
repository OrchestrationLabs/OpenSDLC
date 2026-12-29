using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Api.Runs;

/// <summary>One visit to a stage.</summary>
public sealed record StageResponse(Guid Id, string Name)
{
    internal static StageResponse From(StageDetails stage) => new(stage.Id.Value, stage.Name.ToString());
}
