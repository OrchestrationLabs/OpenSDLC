using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Support.Builders;

/// <summary>Builds runs in Planning with ids of their own.</summary>
internal static class RunBuilder
{
    public static Run Build() => new(
        new RunId(Guid.NewGuid()),
        HumanText.From("Send one notification")!,
        new StageDetails(new StageRunId(Guid.NewGuid()), StageName.Planning),
        new OperationId(Guid.NewGuid()));

    /// <summary>A run whose finished plan has two revisions and waits for approval.</summary>
    public static Run BuildWithWaitingPlan()
    {
        var run = Build();
        run.ProposePlan(revision: 1, "first plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        run.ProposePlan(revision: 2, "second plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);
        return run;
    }
}
