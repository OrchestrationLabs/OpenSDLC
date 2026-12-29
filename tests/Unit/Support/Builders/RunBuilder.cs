using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Support.Builders;

/// <summary>Builds a new run in Planning with ids of its own.</summary>
internal static class RunBuilder
{
    public static Run Build() => new(
        new RunId(Guid.NewGuid()),
        HumanText.From("Send one notification")!,
        new StageDetails(new StageRunId(Guid.NewGuid()), StageName.Planning),
        new OperationId(Guid.NewGuid()));
}
