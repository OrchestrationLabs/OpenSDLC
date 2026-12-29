using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Agents;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 6. The process dies while a timeout is pending, and a fresh host starts on the same database.</summary>
public sealed class TimeoutAcrossRestartTests(PostgresFixture postgres)
{
    private static readonly TimeSpan Due = TimeSpan.FromSeconds(6);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    /// <param name="secondsDown">How long no host runs. The longer one lasts past the due time.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public async Task TheTimeoutFiresOnceAtItsDueTime(int secondsDown)
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.ImpatientPlanThenBuild);
        var run = Guid.NewGuid();

        using (var doomed = HostProcess.Start(database, nameof(SilentAgent), run))
        {
            await database.WaitForAssignmentAsync(run);
            await doomed.KillAsync();
        }

        await Task.Delay(TimeSpan.FromSeconds(secondsDown), Token);
        await using var second = await RunningHost.StartAsync(
            database, services => services.AddSingleton<IAgent, SilentAgent>());
        var restarted = TimeProvider.System.GetUtcNow();
        await database.WaitForAsync(run, progress => progress.Status == RunStatus.Paused);
        await Task.Delay(TrialHost.PollingTime * 3, Token);

        var events = (await database.ReadAsync(run))!.Events;
        Assert.Equal([RunEventKind.StageEntered, RunEventKind.Paused], events.Select(one => one.Kind));
        var due = events[0].Time + Due;
        var expected = due > restarted ? due : restarted;
        Assert.InRange(events[1].Time, due, expected + (TrialHost.PollingTime * 3));
    }
}
