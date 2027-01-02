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

    public static TheoryData<AgentOutputRefusal, int> Limits => new()
    {
        { AgentOutputRefusal.QuestionTooLong, AgentOutputLimits.MaxQuestionLength },
        { AgentOutputRefusal.PlanTooLong, AgentOutputLimits.MaxPlanLength },
        { AgentOutputRefusal.PatchTooLong, AgentOutputLimits.MaxPatchLength },
    };

    [Theory]
    [MemberData(nameof(Limits))]
    public void OutputIsTakenWholeUpToTheLimit(AgentOutputRefusal refusal, int limit)
    {
        var text = Text(limit);

        Assert.Null(Report(refusal, text));

        Assert.Equal(text, TextOf(Assert.Single(_run.Thread)));
    }

    [Theory]
    [MemberData(nameof(Limits))]
    public void LongerOutputIsRefusedAndEndsTheStage(AgentOutputRefusal refusal, int limit)
    {
        Assert.Equal(refusal, Report(refusal, Text(limit + 1)));

        var stopped = Assert.IsType<AgentStoppedEntry>(Assert.Single(_run.Thread));
        Assert.Equal(new RefusedOutput(refusal, limit), stopped.Refused);
        Assert.True(_run.IsFinished);
    }

    [Theory]
    [InlineData(AgentOutputRefusal.QuestionTooLong)]
    [InlineData(AgentOutputRefusal.PlanTooLong)]
    [InlineData(AgentOutputRefusal.PatchTooLong)]
    public void OneOutputTooManyIsRefusedAndEndsTheStage(AgentOutputRefusal kind)
    {
        for (var count = 1; count <= AgentOutputLimits.MaxOutputs; count++)
        {
            Assert.Null(Report(kind, "text"));
        }

        Assert.Equal(AgentOutputRefusal.TooManyOutputs, Report(kind, "text"));

        Assert.Equal(AgentOutputLimits.MaxOutputs + 1, _run.Thread.Count);
        var stopped = Assert.IsType<AgentStoppedEntry>(_run.Thread[^1]);
        Assert.Equal(new RefusedOutput(AgentOutputRefusal.TooManyOutputs, AgentOutputLimits.MaxOutputs), stopped.Refused);
        Assert.True(_run.IsFinished);
    }

    [Fact]
    public void TheNextStageCountsItsOwnOutputs()
    {
        for (var revision = 1; revision <= AgentOutputLimits.MaxOutputs; revision++)
        {
            _run.ProposePlan(revision, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);
        }

        _run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);
        _run.Approve(
            new PlanApproval(_run.Id, _run.Stage.Id, AgentOutputLimits.MaxOutputs, RunBuilder.Operator),
            new StageRunId(Guid.NewGuid()),
            new OperationId(Guid.NewGuid()),
            DateTimeOffset.UnixEpoch);

        Assert.Null(Report(AgentOutputRefusal.PatchTooLong, "patch"));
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

    private static string? TextOf(ThreadEntry entry) => entry switch
    {
        QuestionEntry asked => asked.Prompt,
        PlanEntry plan => plan.Text,
        PatchEntry proposed => proposed.Patch,
        _ => null,
    };

    /// <summary>Hands over the kind of output that the refusal is about.</summary>
    private AgentOutputRefusal? Report(AgentOutputRefusal kind, string text) => kind switch
    {
        AgentOutputRefusal.QuestionTooLong =>
            _run.Ask(new QuestionId(Guid.NewGuid()), text, DateTimeOffset.UnixEpoch, isSimulated: true).Refusal,
        AgentOutputRefusal.PlanTooLong =>
            _run.ProposePlan(_run.Thread.Count + 1, text, DateTimeOffset.UnixEpoch, isSimulated: true).Refusal,
        AgentOutputRefusal.PatchTooLong =>
            _run.ProposePatch(text, DateTimeOffset.UnixEpoch, isSimulated: true).Refusal,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };
}
