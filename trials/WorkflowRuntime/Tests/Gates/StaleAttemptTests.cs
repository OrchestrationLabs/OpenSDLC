using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 5. A message of an earlier attempt arrives after a new attempt started.</summary>
public sealed class StaleAttemptTests(PostgresFixture postgres)
{
    private const string Stale = "The attempt is no longer current.";

    [Fact]
    public async Task ALateReplyAndALateTimeoutChangeNothingAndAreRecorded()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.ImpatientPlanThenBuild);
        await using var host = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, SilentAgent>());
        var run = Guid.NewGuid();
        await host.SendAsync(new StartRun(run, 1));
        var old = (await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused)).Attempt;
        await host.SendAsync(new ResumeRun(run, old));
        var current = (await database.WaitForAsync(run, progress => progress.Attempt != old)).Attempt;

        await host.SendAsync(new AssignmentCompleted(run, old, 1, "Too late"));
        await host.SendAsync(new StageTimeout(run, old, TimeSpan.Zero));
        var after = await database.WaitForAsync(run, progress => Ignored(progress).Count() == 2);

        Assert.Equal((RunStatus.Running, Columns.Plan, current), (after.Status, after.Column, after.Attempt));
        Assert.Empty(after.Results);
        Assert.All(Ignored(after), one => Assert.Equal(old, one.Attempt));
        Assert.All(Ignored(after), one => Assert.StartsWith(Stale, one.Detail, StringComparison.Ordinal));
    }

    [Fact]
    public async Task ARepeatedResumeDoesNotContinueALaterPause()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        await using var host = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, FailingAgent>());
        var run = Guid.NewGuid();
        await host.SendAsync(new StartRun(run, 1));
        var first = (await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused)).Attempt;
        await host.SendAsync(new ResumeRun(run, first));
        var second = await database.WaitForAsync(
            run, progress => progress.Status == RunStatus.Paused && progress.Attempt != first);

        await host.SendAsync(new ResumeRun(run, first));
        var after = await database.WaitForAsync(run, progress => Ignored(progress).Any());

        Assert.Equal((RunStatus.Paused, second.Attempt), (after.Status, after.Attempt));
        Assert.Equal($"{Stale} Resume.", Assert.Single(Ignored(after)).Detail);
    }

    [Fact]
    public async Task ALateAssignmentOfAnEarlierAttemptStartsNoAgent()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        await using var host = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, FailingAgent>());
        var run = Guid.NewGuid();
        await host.SendAsync(new StartRun(run, 1));
        var first = (await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused)).Attempt;
        await host.SendAsync(new ResumeRun(run, first));
        await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused && progress.Attempt != first);
        var before = await database.AssignmentsAsync(run);

        await host.DeliverAsync(new StartAssignment(run, first, 1, Columns.Plan));

        Assert.Equal(before, await database.AssignmentsAsync(run));
    }

    [Fact]
    public async Task ALateAssignmentOfAFinishedRunStartsNoAgent()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        await using var host = await RunningHost.StartAsync(database);
        var run = Guid.NewGuid();
        await host.SendAsync(new StartRun(run, 1));
        var last = (await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished)).Attempt;
        var before = await database.AssignmentsAsync(run);

        await host.DeliverAsync(new StartAssignment(run, last, 1, Columns.Build));

        Assert.Equal(before, await database.AssignmentsAsync(run));
    }

    private static IEnumerable<RunEvent> Ignored(RunProgress progress) =>
        progress.Events.Where(one => one.Kind == RunEventKind.Ignored);
}
