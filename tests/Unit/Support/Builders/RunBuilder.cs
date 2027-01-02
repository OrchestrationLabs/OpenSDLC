using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Support.Builders;

/// <summary>Builds runs in Planning with ids of their own.</summary>
internal static class RunBuilder
{
    /// <summary>Approves every plan in these tests.</summary>
    public static readonly OperatorId Operator = new("operator");

    public static Run Build() => new(
        new RunId(Guid.NewGuid()),
        HumanText.From("Send one notification")!,
        new StageDetails(new StageRunId(Guid.NewGuid()), StageName.Planning),
        new OperationId(Guid.NewGuid()));

    /// <summary>A run whose finished plan has two revisions and waits for approval.</summary>
    public static Run BuildWithWaitingPlan(string plan = "second plan")
    {
        var run = Build();
        run.ProposePlan(revision: 1, "first plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        run.ProposePlan(revision: 2, plan, DateTimeOffset.UnixEpoch, isSimulated: true);
        run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);
        return run;
    }

    /// <summary>A run whose plan was approved and whose agent finished the patch.</summary>
    public static Run BuildFinished()
    {
        var run = BuildWithWaitingPlan();
        run.Approve(
            new PlanApproval(run.Id, run.Stage.Id, Revision: 2, Operator),
            new StageRunId(Guid.NewGuid()),
            new OperationId(Guid.NewGuid()),
            DateTimeOffset.UnixEpoch);
        run.ProposePatch("patch", DateTimeOffset.UnixEpoch, isSimulated: true);
        run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);
        return run;
    }
}
