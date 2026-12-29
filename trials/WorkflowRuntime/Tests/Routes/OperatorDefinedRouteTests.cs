using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Routes;

/// <summary>Task 1.1. The same running host executes whatever columns an operator publishes.</summary>
public sealed class OperatorDefinedRouteTests(PostgresFixture postgres)
{
    private const string BuildThenPlan =
        """
        [
          { "name": "Plan", "next": null, "agents": 1, "timeout": "00:01:00" },
          { "name": "Build", "next": "Plan", "agents": 1, "timeout": "00:01:00" }
        ]
        """;

    private const string OtherColumns =
        """
        [
          { "name": "Triage", "next": "Security", "agents": 1, "timeout": "00:01:00" },
          { "name": "Release notes", "next": null, "agents": 1, "timeout": "00:01:00" },
          { "name": "Security", "next": "Release notes", "agents": 3, "timeout": "00:01:00" }
        ]
        """;

    [Fact]
    public async Task OneHostRunsColumnsPublishedWhileItRuns()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await using var host = await RunningHost.StartAsync(database);

        await database.PublishAsync(1, "Plan", Columns.PlanThenBuild);
        Assert.Equal(["Plan", "Build"], await RouteAsync(database, host, 1));

        await database.PublishAsync(2, "Build", BuildThenPlan);
        Assert.Equal(["Build", "Plan"], await RouteAsync(database, host, 2));

        await database.PublishAsync(3, "Triage", OtherColumns);
        Assert.Equal(["Triage", "Security", "Release notes"], await RouteAsync(database, host, 3));
    }

    private static async Task<IEnumerable<string>> RouteAsync(TrialDatabase database, RunningHost host, int version)
    {
        var run = Guid.NewGuid();
        await host.SendAsync(new StartRun(run, version));
        var finished = await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished);

        Assert.Equal(version, finished.WorkflowVersion);
        Assert.All(await database.AssignmentsAsync(run), assignment => Assert.Equal(1, assignment.Deliveries));
        return finished.Events.Where(one => one.Kind == RunEventKind.StageEntered).Select(one => one.Column);
    }
}
