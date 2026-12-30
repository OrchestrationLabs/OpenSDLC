using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Fakes;
using OpenSDLC.Trials.WorkflowRuntime.Messages;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Gates;

/// <summary>Gate 4. Two agents of one stage finish at the same moment.</summary>
public sealed class SimultaneousCompletionTests(PostgresFixture postgres)
{
    [Fact]
    public async Task BothResultsAreRecordedAndTheStageAdvancesOnce()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanByTwoThenBuild);
        await using var host = await RunningHost.StartAsync(database, services => services
            .AddSingleton<PostgresWorkflowStore>()
            .AddSingleton<MeetingWorkflowStore>()
            .AddSingleton<IWorkflowStore>(provider => provider.GetRequiredService<MeetingWorkflowStore>()));
        var run = Guid.NewGuid();

        await host.SendAsync(new StartRun(run, 1));
        var finished = await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished);

        Assert.Equal(
            [
                RunEventKind.StageEntered, RunEventKind.ResultRecorded, RunEventKind.ResultRecorded,
                RunEventKind.StageEntered, RunEventKind.ResultRecorded, RunEventKind.Finished,
            ],
            finished.Events.Select(one => one.Kind));
        Assert.Equal(3, (await database.AssignmentsAsync(run)).Count);
        Assert.Equal(0, await database.DeadLettersAsync());

        // Start, two results that met, one of them again after the conflict, and the result of Build.
        var store = host.Services.GetRequiredService<MeetingWorkflowStore>();
        Assert.Equal((true, 5), (store.HaveMet, store.Reads));
    }

    /// <summary>With retries alone, some runs of this size used up their retries and paused.</summary>
    [Fact]
    public async Task TwentyAgentsNeedNoRetryWhenEachRunIsHandledInOrder()
    {
        await using var database = await postgres.CreateDatabaseAsync();
        await database.PublishAsync(1, Columns.Plan, Columns.PlanByTwentyThenBuild);
        await using var host = await RunningHost.StartAsync(
            database,
            services => services
                .AddSingleton<PostgresWorkflowStore>()
                .AddSingleton<CountingWorkflowStore>()
                .AddSingleton<IWorkflowStore>(provider => provider.GetRequiredService<CountingWorkflowStore>()),
            ordered: true);
        var runs = Enumerable.Range(0, 3).Select(_ => Guid.NewGuid()).ToList();

        foreach (var run in runs)
        {
            await host.SendAsync(new StartRun(run, 1));
        }

        foreach (var run in runs)
        {
            await database.WaitForAsync(run, progress => progress.Status == RunStatus.Finished);
            Assert.Equal(21, (await database.AssignmentsAsync(run)).Count);
        }

        // One read for each start and each of the 21 results. A retry would read again.
        Assert.Equal(runs.Count * 22, host.Services.GetRequiredService<CountingWorkflowStore>().Reads);

        Assert.Equal(0, await database.DeadLettersAsync());
    }
}
