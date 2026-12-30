using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;
using Wolverine;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 3. A message fails on every delivery.</summary>
public sealed class FailingMessageTests(PostgresFixture postgres)
{
    private static readonly string Failure = typeof(DependencyUnavailableException).FullName!;

    /// <param name="ordered">Whether each run is handled in order.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AFailedAssignmentPausesTheRunAndCanBeReplayed(bool ordered)
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        var run = Guid.NewGuid();

        await using (var host = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, FailingAgent>(), ordered))
        {
            await host.SendAsync(new StartRun(run, 1));
            await AssertPausedOnceAsync(database, run, $"StartAssignment failed 3 times with {Failure}.");
            Assert.Equal(3, Assert.Single(await database.AssignmentsAsync(run)).Deliveries);
        }

        await using var repaired = await RunningHost.StartAsync(database, ordered: ordered);
        await database.ReplayDeadLettersAsync();
        var replayed = await database.WaitForAsync(run, progress => progress.Results.Count == 1);
        Assert.Equal(RunStatus.Paused, replayed.Status);

        await repaired.SendAsync(new ResumeRun(run, replayed.Attempt));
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

        var paused = await database.ReadAsync(run);
        await host.SendAsync(new ResumeRun(run, paused!.Attempt));
        var refused = await database.WaitForAsync(run, progress => progress.Events[^1].Kind == RunEventKind.Ignored);
        Assert.Equal(RunStatus.Paused, refused.Status);
        Assert.StartsWith($"ResumeRun failed 3 times with {Failure}.", refused.Events[^1].Detail, StringComparison.Ordinal);
    }

    /// <summary>A message without a fault handler could fail for good and leave its run waiting forever.</summary>
    [Fact]
    public void EveryMessageOfARunningRunHasAFaultHandler()
    {
        var sent = typeof(StartRun).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(StartRun).Namespace && type != typeof(StartRun))
            .Select(type => typeof(Fault<>).MakeGenericType(type));
        var handled = typeof(RunSaga).GetMethods()
            .Where(method => method.Name == nameof(RunSaga.Handle))
            .Select(method => method.GetParameters()[0].ParameterType);

        Assert.Empty(sent.Except(handled));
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
