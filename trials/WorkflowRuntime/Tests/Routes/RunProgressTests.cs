using OpenSDLC.Trials.WorkflowRuntime.Domain;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Routes;

public sealed class RunProgressTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UnixEpoch;

    /// <param name="stranger">A number that no agent of this stage has.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void AResultOfAnAgentWithoutAnAssignmentDoesNotCount(int stranger)
    {
        var workflow = Workflow.Create(1, "A", [new("A", null, 2, TimeSpan.FromMinutes(1))]).Value!;
        var (progress, start) = RunProgress.Begin(workflow, Now);
        progress.Complete(new AgentResult(start.Attempt, 1, "Expected"), workflow, Now);

        progress.Complete(new AgentResult(start.Attempt, stranger, "Unexpected"), workflow, Now);

        Assert.Equal(RunStatus.Running, progress.Status);
        Assert.Equal([1], progress.Results.Keys);
        Assert.Equal((RunEventKind.Ignored, $"Agent {stranger} has no assignment."), (progress.Events[^1].Kind, progress.Events[^1].Detail));
    }
}
