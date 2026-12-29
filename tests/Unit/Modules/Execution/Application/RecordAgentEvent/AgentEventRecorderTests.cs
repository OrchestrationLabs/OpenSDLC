using System.Diagnostics;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Application.RecordAgentEvent;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.UnitTests.Support.Builders;

namespace OpenSDLC.UnitTests.Modules.Execution.Application.RecordAgentEvent;

public sealed class AgentEventRecorderTests
{
    private readonly InMemoryRunStore _runs = new();

    private readonly Run _run = RunBuilder.Build();

    private OperationId Current => _run.Operation;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ARepeatedEventIsRecordedOnce()
    {
        await RecordAsync(Plan(Current, 1), Plan(Current, 2), Plan(Current, 1), Plan(Current, 2), Plan(Current, 3));

        Assert.Equal(3, _run.Thread.Count);
    }

    [Theory]
    [InlineData(true, 3)]
    [InlineData(false, 2)]
    public async Task AnEventOfOtherWorkOrAfterAGapChangesNothing(bool isCurrent, int sequence)
    {
        var unexpected = Plan(isCurrent ? Current : new OperationId(Guid.NewGuid()), sequence);
        await RecordAsync(Plan(Current, 1));

        await Assert.ThrowsAsync<InvalidOperationException>(() => RecordAsync(unexpected));

        Assert.Single(_run.Thread);
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task AFailureOfTheCurrentWorkIsShownOnce(bool isCurrent, int expected)
    {
        await _runs.AddAsync(_run, Token);
        var operation = isCurrent ? Current : new OperationId(Guid.NewGuid());

        await Recorder().RecordFailureAsync(_run.Id, operation, Token);
        await Recorder().RecordFailureAsync(_run.Id, operation, Token);

        Assert.Equal(expected, _run.Thread.OfType<AgentStoppedEntry>().Count());
    }

    [Fact]
    public async Task APatchDuringPlanningIsRefused()
    {
        var patch = new PatchProposed(Current, Sequence: 1, IsSimulated: true, "diff");

        await Assert.ThrowsAsync<UnreachableException>(() => RecordAsync(patch));

        Assert.Empty(_run.Thread);
    }

    private static PlanProposed Plan(OperationId operation, int sequence) =>
        new(operation, sequence, IsSimulated: true, Revision: sequence, "plan");

    private AgentEventRecorder Recorder() => new(_runs, TimeProvider.System);

    private async Task RecordAsync(params AgentEvent[] reports)
    {
        await _runs.AddAsync(_run, Token);

        foreach (var reported in reports)
        {
            await Recorder().RecordAsync(_run.Id, reported, Token);
        }
    }
}
