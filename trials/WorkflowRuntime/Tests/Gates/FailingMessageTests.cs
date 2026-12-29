using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 3. A message fails on every delivery.</summary>
public sealed class FailingMessageTests(PostgresFixture postgres)
{
    private static readonly string Failure = typeof(DependencyUnavailableException).FullName!;

    [Fact]
    public async Task AFailedAssignmentPausesTheRunAndCanBeReplayed()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        var run = Guid.NewGuid();

        await using (var host = await RunningHost.StartAsync(database, services => services.AddSingleton<IAgent, FailingAgent>()))
        {
            await host.SendAsync(new StartRun(run, 1));
            await AssertPausedOnceAsync(database, run, $"StartAssignment failed 3 times with {Failure}.");
            Assert.Equal(3, Assert.Single(await database.AssignmentsAsync(run)).Deliveries);
        }

        await using var repaired = await RunningHost.StartAsync(database);
        await database.ReplayDeadLettersAsync();
        await database.WaitForAsync(run, progress => progress.Results.Count == 1);
        Assert.Equal(RunStatus.Paused, (await database.ReadAsync(run))!.Status);

        await repaired.SendAsync(new ResumeRun(run));
        await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished);
        Assert.Equal(0, await database.DeadLettersAsync());
        Assert.Equal([Columns.Build, Columns.Plan], (await database.AssignmentsAsync(run)).Select(one => one.Stage));
    }

    [Fact]
    public async Task AResultThatTheSagaCannotHandlePausesTheRunToo()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        await using var host = await RunningHost.StartAsync(database, services => services
            .AddSingleton<PostgresWorkflowStore>()
            .AddSingleton<IWorkflowStore, FailingWorkflowStore>());
        var run = Guid.NewGuid();

        await host.SendAsync(new StartRun(run, 1));

        await AssertPausedOnceAsync(database, run, $"AssignmentCompleted failed 3 times with {Failure}.");
    }

    private static async Task AssertPausedOnceAsync(TrialDatabase database, Guid run, string reason)
    {
        await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused);

        // A second report of the same failure would arrive by now.
        await Task.Delay(TrialHost.PollingTime * 2, TestContext.Current.CancellationToken);
        var paused = await database.ReadAsync(run);

        Assert.Equal([RunEventKind.StageEntered, RunEventKind.Paused], paused!.Events.Select(one => one.Kind));
        Assert.Equal(reason, paused.Events[^1].Detail);
        Assert.Equal(1, await database.DeadLettersAsync());
    }
}
