using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.Rules;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.UnitTests.Support.Builders;

namespace OpenSDLC.UnitTests.Modules.Execution.Domain.Entities;

public sealed class RunOutputLimitTests
{
    private readonly Run _run = RunBuilder.Build();

    [Theory]
    [InlineData(AgentOutputLimits.MaxPlanLength, null)]
    [InlineData(AgentOutputLimits.MaxPlanLength + 1, AgentOutputRefusal.PlanTooLong)]
    public void APlanIsTakenWholeUpToTheLimit(int length, AgentOutputRefusal? expected)
    {
        var plan = Text(length);

        var proposed = _run.ProposePlan(revision: 1, plan, DateTimeOffset.UnixEpoch, isSimulated: true);

        Assert.Equal(expected, proposed.Refusal);
        AssertTakenOrRefused(plan, (_run.Thread[^1] as PlanEntry)?.Text, expected, AgentOutputLimits.MaxPlanLength);
    }

    [Theory]
    [InlineData(AgentOutputLimits.MaxPatchLength, null)]
    [InlineData(AgentOutputLimits.MaxPatchLength + 1, AgentOutputRefusal.PatchTooLong)]
    public void APatchIsTakenWholeUpToTheLimit(int length, AgentOutputRefusal? expected)
    {
        var patch = Text(length);

        var proposed = _run.ProposePatch(patch, DateTimeOffset.UnixEpoch, isSimulated: true);

        Assert.Equal(expected, proposed.Refusal);
        AssertTakenOrRefused(patch, (_run.Thread[^1] as PatchEntry)?.Patch, expected, AgentOutputLimits.MaxPatchLength);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void AfterARefusedPlanNoRevisionCanBeApproved(int revision)
    {
        _run.ProposePlan(revision: 1, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        _run.ProposePlan(
            revision: 2, Text(AgentOutputLimits.MaxPlanLength + 1), DateTimeOffset.UnixEpoch, isSimulated: true);

        var approved = _run.Approve(
            new PlanApproval(_run.Id, _run.Stage.Id, revision, RunBuilder.Operator),
            new StageRunId(Guid.NewGuid()),
            new OperationId(Guid.NewGuid()),
            DateTimeOffset.UnixEpoch);

        Assert.Equal(ApprovePlanRefusal.NoPlanWaiting, approved.Refusal);
        Assert.True(_run.IsFinished);
    }

    private static string Text(int length) => new('a', length);

    private void AssertTakenOrRefused(string sent, string? stored, AgentOutputRefusal? refusal, int limit)
    {
        if (refusal is { } reason)
        {
            var stopped = Assert.IsType<AgentStoppedEntry>(Assert.Single(_run.Thread));
            Assert.Equal(new RefusedOutput(reason, limit), stopped.Refused);
        }
        else
        {
            Assert.Equal(sent, stored);
        }
    }
}
