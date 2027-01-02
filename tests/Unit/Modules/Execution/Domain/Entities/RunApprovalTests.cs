using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.SharedKernel;
using OpenSDLC.UnitTests.Support.Builders;

namespace OpenSDLC.UnitTests.Modules.Execution.Domain.Entities;

public sealed class RunApprovalTests
{
    private readonly Run _run = RunBuilder.BuildWithWaitingPlan();
    private readonly StageRunId _planning;

    public RunApprovalTests() => _planning = _run.Stage.Id;

    [Fact]
    public void AnApprovalMovesTheRunToImplementation()
    {
        var operation = new OperationId(Guid.NewGuid());
        var planning = _run.Stage;

        var approved = Approve(_run, operation: operation);

        Assert.Equal("second plan", approved.Value?.Text);
        Assert.Equal((StageName.Implementation, operation), (_run.Stage.Name, _run.Operation));
        Assert.Collection(
            _run.Thread.Skip(3),
            entry => Assert.Equal(
                new PlanApprovedEntry(entry.Header with { Stage = planning }, Revision: 2, RunBuilder.Operator), entry),
            entry => Assert.Equal(_run.Stage, Assert.IsType<StageEnteredEntry>(entry).Header.Stage));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void AnotherRevisionIsRefused(int revision) =>
        AssertRefused(ApprovePlanRefusal.OtherRevision, _run, Approve(_run, revision));

    [Theory]
    [InlineData(null, 0)]
    [InlineData(null, -1)]
    [InlineData(2, 2)]
    [InlineData(2, 1)]
    public void ARevisionThatIsNotHigherChangesNothing(int? last, int revision)
    {
        var run = RunBuilder.Build();
        if (last is { } earlier)
        {
            run.ProposePlan(earlier, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        }

        var before = run.Thread.Count;

        Assert.Throws<InvalidOperationException>(
            () => run.ProposePlan(revision, "other plan", DateTimeOffset.UnixEpoch, isSimulated: true));

        Assert.Equal(before, run.Thread.Count);
    }

    [Fact]
    public void AnUnfinishedPlanIsRefused()
    {
        var run = RunBuilder.Build();
        run.ProposePlan(revision: 2, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);

        AssertRefused(ApprovePlanRefusal.NoPlanWaiting, run, Approve(run));
    }

    [Fact]
    public void APlanOfAStoppedAgentIsRefused()
    {
        var run = RunBuilder.Build();
        run.ProposePlan(revision: 2, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        run.StopAgent(run.Operation, DateTimeOffset.UnixEpoch);

        AssertRefused(ApprovePlanRefusal.NoPlanWaiting, run, Approve(run));
    }

    [Fact]
    public void AnUnknownStageIsRefused() =>
        AssertRefused(
            ApprovePlanRefusal.UnknownStage, _run, Approve(_run, stage: new StageRunId(Guid.NewGuid())));

    [Fact]
    public void AStageThatWasApprovedTakesNoOtherRevision()
    {
        Approve(_run);

        Assert.Equal(ApprovePlanRefusal.NoPlanWaiting, Approve(_run, revision: 1, _planning).Refusal);
        Assert.True(_run.HasApproved(new PlanApproval(_run.Id, _planning, Revision: 2, RunBuilder.Operator)));
        Assert.False(_run.HasApproved(new PlanApproval(_run.Id, _planning, Revision: 1, RunBuilder.Operator)));
    }

    [Fact]
    public void TheNextStageCountsItsOwnEvents()
    {
        var run = RunBuilder.Build();
        var planning = run.Operation;
        run.TryAcceptEvent(planning, 1);
        run.ProposePlan(revision: 2, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);
        Approve(run, operation: new OperationId(Guid.NewGuid()));

        Assert.True(run.TryAcceptEvent(run.Operation, 1));
        Assert.Throws<InvalidOperationException>(() => run.TryAcceptEvent(planning, 2));
    }

    [Fact]
    public void AMessageForTheStageTheRunLeftIsRefused()
    {
        Approve(_run);
        var late = new HumanMessage(new MessageId(Guid.NewGuid()), _planning, null, HumanText.From("late")!);

        Assert.Equal(SendMessageRefusal.StageLeft, _run.Send(late, DateTimeOffset.UnixEpoch).Refusal);
        Assert.Null(_run.Send(late with { Stage = _run.Stage.Id }, DateTimeOffset.UnixEpoch).Refusal);
    }

    [Fact]
    public void ARunIsFinishedOnlyWhenNothingCanContinueIt()
    {
        var stopped = RunBuilder.Build();
        stopped.StopAgent(stopped.Operation, DateTimeOffset.UnixEpoch);
        var approved = RunBuilder.BuildWithWaitingPlan();
        Approve(approved);

        Assert.All([RunBuilder.Build(), _run, approved], run => Assert.False(run.IsFinished));
        Assert.All([stopped, RunBuilder.BuildFinished()], run => Assert.True(run.IsFinished));
    }

    [Fact]
    public void OnlyWhatTheAgentReportsIsSimulated()
    {
        var note = new HumanMessage(new MessageId(Guid.NewGuid()), _planning, null, HumanText.From("note")!);

        _run.Send(note, DateTimeOffset.UnixEpoch);
        Approve(_run);
        _run.StopAgent(_run.Operation, DateTimeOffset.UnixEpoch);

        Assert.All(
            _run.Thread,
            entry => Assert.Equal(entry is PlanEntry or StageFinishedEntry, entry.Header.IsSimulated));
        Assert.IsType<AgentStoppedEntry>(_run.Thread[^1]);
    }

    private static Result<PlanEntry, ApprovePlanRefusal> Approve(
        Run run, int revision = 2, StageRunId? stage = null, OperationId operation = default) =>
        run.Approve(
            new PlanApproval(run.Id, stage ?? run.Stage.Id, revision, RunBuilder.Operator),
            new StageRunId(Guid.NewGuid()),
            operation,
            DateTimeOffset.UnixEpoch);

    private static void AssertRefused(
        ApprovePlanRefusal expected, Run run, Result<PlanEntry, ApprovePlanRefusal> result)
    {
        Assert.Equal(expected, result.Refusal);
        Assert.Equal(StageName.Planning, run.Stage.Name);
        Assert.DoesNotContain(run.Thread, entry => entry is PlanApprovedEntry);
    }
}
