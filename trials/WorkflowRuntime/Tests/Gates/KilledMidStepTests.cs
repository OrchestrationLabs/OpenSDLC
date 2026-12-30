using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 1. The process dies while a handler runs, and a fresh host starts on the same database.</summary>
public sealed class KilledMidStepTests(PostgresFixture postgres)
{
    /// <param name="fault">Where the process dies: before or after the agent's work, or in the saga's handler.</param>
    /// <param name="deliveries">How often the agent gets the assignment. The work is done once.</param>
    /// <param name="ordered">Whether each run is handled in order.</param>
    [Theory]
    [InlineData(nameof(HangingAgent), 2, false)]
    [InlineData(nameof(HangingAfterWorkAgent), 2, false)]
    [InlineData(nameof(HangingWorkflowStore), 1, false)]
    [InlineData(nameof(HangingWorkflowStore), 1, true)]
    public async Task TheStepCompletesOnceAfterAKill(string fault, int deliveries, bool ordered)
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanThenBuild);
        var run = Guid.NewGuid();

        using (var doomed = HostProcess.Start(database, fault, run, ordered))
        {
            await doomed.WaitUntilHoldingAsync();
            await doomed.KillAsync();
        }

        var killed = await database.ReadAsync(run);
        Assert.Equal((Columns.Plan, RunStatus.Running), (killed!.Column, killed.Status));

        await using var fresh = await RunningHost.StartAsync(database, ordered: ordered);
        var finished = await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished);

        Assert.Equal(
            [
                RunEventKind.StageEntered, RunEventKind.ResultRecorded,
                RunEventKind.StageEntered, RunEventKind.ResultRecorded, RunEventKind.Finished,
            ],
            finished.Events.Select(one => one.Kind));
        Assert.Equal(
            [(Columns.Build, 1), (Columns.Plan, deliveries)],
            (await database.AssignmentsAsync(run)).Select(one => (one.Stage, one.Deliveries)));
        Assert.Equal([Columns.Build, Columns.Plan], await database.RemoteWorkAsync(run));
    }
}
