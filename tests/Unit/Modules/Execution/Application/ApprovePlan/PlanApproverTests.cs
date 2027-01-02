using OpenSDLC.Modules.Execution.Application.ApprovePlan;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.UnitTests.Support.Builders;
using OpenSDLC.UnitTests.Support.Fakes;

namespace OpenSDLC.UnitTests.Modules.Execution.Application.ApprovePlan;

public sealed class PlanApproverTests
{
    private readonly InMemoryRunStore _runs = new();
    private readonly FakeAgentDispatcher _dispatcher = new();
    private readonly PlanApprover _approver;
    private readonly Run _run = RunBuilder.BuildWithWaitingPlan();
    private readonly PlanApproval _approval;

    public PlanApproverTests()
    {
        _approver = new PlanApprover(_runs, _dispatcher, TimeProvider.System);
        _approval = new PlanApproval(_run.Id, _run.Stage.Id, Revision: 2, RunBuilder.Operator);
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ARepeatedApprovalStartsOnePatchFromTheStoredPlan()
    {
        await _runs.AddAsync(_run, Token);

        var first = await _approver.ApproveAsync(_approval, Token);
        var repeated = await _approver.ApproveAsync(_approval, Token);

        Assert.Equal(StageName.Implementation, first.Value?.Stage.Name);
        Assert.Equal(first.Value, repeated.Value);
        Assert.Equal(
            new PatchAssignment(_run.Operation, _run.Objective.Value, new ApprovedPlan(2, "second plan")),
            Assert.Single(_dispatcher.Assignments));
    }

    [Fact]
    public async Task HiddenCharactersOfAnApprovedPlanReachTheNextAgentUnchanged()
    {
        const string plan = " Pay \u202Eeno\u202C\u200B now\r\n\U000E0041 ";
        var run = RunBuilder.BuildWithWaitingPlan(plan);
        await _runs.AddAsync(run, Token);

        await _approver.ApproveAsync(_approval with { Run = run.Id, Stage = run.Stage.Id }, Token);

        var assignment = Assert.IsType<PatchAssignment>(Assert.Single(_dispatcher.Assignments));
        Assert.Equal(plan, assignment.Plan.Text);
    }

    [Fact]
    public async Task ARefusedApprovalStartsNothing()
    {
        await _runs.AddAsync(_run, Token);

        var refused = await _approver.ApproveAsync(_approval with { Revision = 1 }, Token);

        Assert.Equal(ApprovePlanRefusal.OtherRevision, refused.Refusal);
        Assert.Empty(_dispatcher.Assignments);
    }

    [Fact]
    public async Task AnUnknownRunIsRefused() =>
        Assert.Equal(ApprovePlanRefusal.UnknownStage, (await _approver.ApproveAsync(_approval, Token)).Refusal);
}
