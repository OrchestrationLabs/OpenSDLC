using OpenSDLC.Trials.WorkflowRuntime.Domain;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Routes;

public sealed class WorkflowTests
{
    private static readonly TimeSpan Minute = TimeSpan.FromMinutes(1);

    public static TheoryData<WorkflowRefusal?, Column[]> Routes => new()
    {
        { null, [new("A", "B", 1, Minute), new("B", null, 1, Minute)] },
        { WorkflowRefusal.RepeatedColumn, [new("A", null, 1, Minute), new("A", null, 1, Minute)] },
        { WorkflowRefusal.UnknownDestination, [new("A", "B", 1, Minute)] },
        { WorkflowRefusal.UnknownDestination, [] },
        { WorkflowRefusal.Loop, [new("A", "B", 1, Minute), new("B", "A", 1, Minute)] },
        { WorkflowRefusal.UnreachableColumn, [new("A", null, 1, Minute), new("B", null, 1, Minute)] },
        { WorkflowRefusal.NoAgent, [new("A", null, 0, Minute)] },
        { WorkflowRefusal.NoTimeout, [new("A", null, 1, TimeSpan.Zero)] },
    };

    [Theory]
    [MemberData(nameof(Routes))]
    public void OnlyACompleteLinearRouteIsPublished(WorkflowRefusal? refusal, Column[] columns) =>
        Assert.Equal(refusal, Workflow.Create(1, "A", columns).Refusal);
}
