using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.RecordAgentEvent;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.Rules;
using OpenSDLC.Modules.Execution.Infrastructure.Dispatch;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.UnitTests.Support.Builders;
using OpenSDLC.UnitTests.Support.Fakes;

namespace OpenSDLC.UnitTests.Modules.Execution.Infrastructure.Dispatch;

public sealed class AgentDispatcherTests
{
    private readonly FakeLogger<AgentDispatcher> _log = new();
    private readonly InMemoryRunStore _runs = new();
    private readonly Run _run = RunBuilder.Build();

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(false, "Information: The agent of run {0} finished.")]
    [InlineData(true, "Error: The agent of run {0} stopped with HttpRequestException.")]
    public async Task ARunIsLoggedFromStartToEnd(bool fails, string lastLine)
    {
        var id = _run.Id.Value.ToString();

        var lines = await DispatchAsync(new FakeAgentRuntime { FailsToStart = fails });

        Assert.Equal(
            [
                $"Information: The agent of run {id} started.",
                $"Scope: Run {id}",
                lastLine.Replace("{0}", id, StringComparison.Ordinal),
            ],
            lines);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task AnAgentThatStopsIsShownInTheConversation(bool failsToStart, bool endsEarly)
    {
        await DispatchAsync(new FakeAgentRuntime { FailsToStart = failsToStart, EndsEarly = endsEarly });

        var thread = await _runs.FollowAsync(_run.Id, after: 0, Token);
        Assert.IsType<AgentStoppedEntry>(await thread!.FirstAsync(Token));
    }

    [Fact]
    public async Task AnAgentWhosePlanIsRefusedIsCancelled()
    {
        var agent = new FakeAgentRuntime { Plan = new string('a', AgentOutputLimits.MaxPlanLength + 1) };

        var lines = await DispatchAsync(agent);

        Assert.EndsWith("stopped with RefusedOutputException.", lines[^1], StringComparison.Ordinal);
        Assert.Equal([_run.Operation], agent.Cancelled);
        Assert.IsType<AgentStoppedEntry>(Assert.Single(_run.Thread));
    }

    private async Task<IReadOnlyList<string>> DispatchAsync(FakeAgentRuntime agent)
    {
        await _runs.AddAsync(_run, Token);
        var recorder = new AgentEventRecorder(_runs, TimeProvider.System);
        using var dispatcher = new AgentDispatcher(agent, recorder, _log);
        await dispatcher.StartAsync(Token);

        dispatcher.Dispatch(_run.Id, new PlanAssignment(_run.Operation, _run.Objective.Value));
        var lines = await _log.ReadAsync(count: 3, Token).ToListAsync(Token);

        await dispatcher.StopAsync(Token);
        return lines;
    }
}
