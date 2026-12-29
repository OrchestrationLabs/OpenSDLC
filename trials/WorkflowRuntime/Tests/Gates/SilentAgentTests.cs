using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 2. The agent takes the work and never replies.</summary>
public sealed class SilentAgentTests(PostgresFixture postgres)
{
    [Fact]
    public async Task TheRunPausesWithTheReasonAndNoLaterStageStarts()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.ImpatientPlanThenBuild);
        await using var host = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, SilentAgent>());
        var run = Guid.NewGuid();

        await host.SendAsync(new StartRun(run, 1));
        var paused = await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused);

        Assert.Equal("Reached its timeout of 00:00:06.", paused.Events[^1].Detail);
        Assert.Equal([RunEventKind.StageEntered, RunEventKind.Paused], paused.Events.Select(one => one.Kind));
        Assert.Equal(Columns.Plan, Assert.Single(await database.AssignmentsAsync(run)).Stage);
    }
}
