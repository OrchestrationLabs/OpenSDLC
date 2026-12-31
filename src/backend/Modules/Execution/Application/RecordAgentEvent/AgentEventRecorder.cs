using System.Diagnostics;
using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.RecordAgentEvent;

/// <summary>Adds what an agent reports to the conversation of its run, each event once.</summary>
internal sealed class AgentEventRecorder(IRunStore runs, TimeProvider clock)
{
    /// <summary>Returns why the run refused the agent's output, or null. After a refusal the stage has ended.</summary>
    public async Task<AgentOutputRefusal?> RecordAsync(RunId id, AgentEvent reported, CancellationToken cancellation)
    {
        var recorded = await runs.UseAsync(id, run => Apply(run, reported, clock.GetUtcNow()), cancellation)
            ?? throw new InvalidOperationException($"{id} is not known.");

        return recorded.Refusal;
    }

    /// <summary>Shows in the conversation that the agent stopped with an error.</summary>
    public async Task RecordFailureAsync(RunId id, OperationId operation, CancellationToken cancellation) =>
        await runs.UseAsync(
            id,
            run =>
            {
                run.StopAgent(operation, clock.GetUtcNow());
                return run;
            },
            cancellation);

    private static Result<Run, AgentOutputRefusal> Apply(Run run, AgentEvent reported, DateTimeOffset time)
    {
        if (!run.TryAcceptEvent(reported.Operation, reported.Sequence))
        {
            return run;
        }

        AgentOutputRefusal? refusal = null;

        switch (run.Stage.Name, reported)
        {
            case (StageName.Planning, PlanProposed plan):
                refusal = run.ProposePlan(plan.Revision, plan.Text, time, plan.IsSimulated).Refusal;
                break;
            case (StageName.Planning, QuestionAsked asked):
                refusal = run.Ask(asked.Question, asked.Prompt, time, asked.IsSimulated).Refusal;
                break;
            case (StageName.Implementation, PatchProposed proposed):
                refusal = run.ProposePatch(proposed.Patch, time, proposed.IsSimulated).Refusal;
                break;
            case (_, WorkCompleted completed):
                run.FinishStage(time, completed.IsSimulated);
                break;
            default:
                throw new UnreachableException($"{run.Stage.Name} cannot report {reported.GetType().Name}.");
        }

        return refusal is { } reason ? reason : run;
    }
}
