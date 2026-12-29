using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.RecordAgentEvent;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Infrastructure.Dispatch;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.UnitTests.Support.Builders;
using OpenSDLC.UnitTests.Support.Fakes;

namespace OpenSDLC.UnitTests.Modules.Execution.Infrastructure.Dispatch;

public sealed class AgentDispatcherTests
{
    private readonly FakeLogger<AgentDispatcher> _log = new();
    private readonly Run _run = RunBuilder.Build();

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

    private async Task<IReadOnlyList<string>> DispatchAsync(FakeAgentRuntime agent)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var recorder = new AgentEventRecorder(new InMemoryRunStore(), TimeProvider.System);
        using var dispatcher = new AgentDispatcher(agent, recorder, _log);
        await dispatcher.StartAsync(cancellation);

        dispatcher.Dispatch(_run.Id, new PlanAssignment(_run.Operation, _run.Objective.Value));
        var lines = await _log.ReadAsync(count: 3, cancellation).ToListAsync(cancellation);

        await dispatcher.StopAsync(cancellation);
        return lines;
    }
}
