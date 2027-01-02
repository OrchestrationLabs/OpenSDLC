using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Application.RecordAgentEvent;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Modules.Execution.Infrastructure.Dispatch;

/// <summary>Runs each assignment in the background until the agent ends it or the application stops.</summary>
internal sealed class AgentDispatcher(
    IAgentRuntime runtime, AgentEventRecorder recorder, ILogger<AgentDispatcher> logger)
    : BackgroundService, IAgentDispatcher
{
    private readonly Channel<DispatchedWork> _queue = Channel.CreateUnbounded<DispatchedWork>();

    public void Dispatch(RunId run, AgentAssignment assignment) =>
        _queue.Writer.TryWrite(new DispatchedWork(run, assignment));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var work in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            _ = RunAsync(work, stoppingToken);
        }
    }

    private async Task RunAsync(DispatchedWork work, CancellationToken stopping)
    {
        DispatchLog.AgentStarted(logger, work.Run.Value);

        try
        {
            await FollowAsync(work, stopping);
            DispatchLog.AgentFinished(logger, work.Run.Value);
        }
        catch (OperationCanceledException) when (stopping.IsCancellationRequested)
        {
            // The application stops. In-memory runs end with it.
        }
        catch (Exception exception)
        {
            DispatchLog.AgentFailed(logger, work.Run.Value, exception.GetType().Name);
            await recorder.RecordFailureAsync(work.Run, work.Assignment.Operation, CancellationToken.None);
        }
    }

    private async Task FollowAsync(DispatchedWork work, CancellationToken stopping)
    {
        using var scope = DispatchLog.BeginRun(logger, work.Run.Value);
        await runtime.StartAsync(work.Assignment, stopping);
        AgentEvent? last = null;

        await foreach (var reported in runtime.ReadEventsAsync(work.Assignment.Operation, stopping))
        {
            if (await recorder.RecordAsync(work.Run, reported, stopping) is not null)
            {
                await runtime.CancelAsync(work.Assignment.Operation, stopping);
                throw new RefusedOutputException();
            }

            last = reported;
        }

        if (last is not { EndsWork: true })
        {
            throw new UnfinishedWorkException();
        }
    }
}
