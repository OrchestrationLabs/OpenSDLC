using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>One assignment is delivered several times at the same moment.</summary>
public sealed class DuplicateAssignmentTests(PostgresFixture postgres)
{
    [Fact]
    public async Task TheWorkOutsideIsDoneOnceAndTheStageAdvancesOnce()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        await using var host = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, MeetingAgent>());
        var run = Guid.NewGuid();
        await host.SendAsync(new StartRun(run, 1));
        await database.WaitForAssignmentAsync(run);
        var first = Assert.Single(await database.AssignmentsAsync(run));
        var again = new StartAssignment(run, first.Attempt, first.Agent, first.Stage);

        await Task.WhenAll(Enumerable.Range(1, MeetingAgent.Deliveries - 1).Select(_ => host.DeliverAsync(again)));
        var finished = await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished);

        Assert.Equal(
            [(Columns.Build, 1), (Columns.Plan, MeetingAgent.Deliveries)],
            (await database.AssignmentsAsync(run)).Select(one => (one.Stage, one.Deliveries)));
        Assert.Equal([Columns.Build, Columns.Plan], await database.RemoteWorkAsync(run));
        Assert.Equal(2, finished.Events.Count(one => one.Kind == RunEventKind.StageEntered));
    }
}
