using System.Diagnostics;
using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.RecordAgentEvent;

/// <summary>Adds what an agent reports to the conversation of its run, each event once.</summary>
internal sealed class AgentEventRecorder(IRunStore runs, TimeProvider clock)
{
    public async Task RecordAsync(RunId id, AgentEvent reported, CancellationToken cancellation) =>
        _ = await runs.UseAsync(id, run => Apply(run, reported, clock.GetUtcNow()), cancellation)
            ?? throw new InvalidOperationException($"{id} is not known.");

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

    private static Run Apply(Run run, AgentEvent reported, DateTimeOffset time)
    {
        if (!run.TryAcceptEvent(reported.Operation, reported.Sequence))
        {
            return run;
        }

        switch (run.Stage.Name, reported)
        {
            case (StageName.Planning, PlanProposed plan):
                run.ProposePlan(plan.Revision, plan.Text, time, plan.IsSimulated);
                break;
            case (StageName.Planning, QuestionAsked asked):
                run.Ask(asked.Question, asked.Prompt, time, asked.IsSimulated);
                break;
            case (StageName.Implementation, PatchProposed proposed):
                run.ProposePatch(proposed.Patch, time, proposed.IsSimulated);
                break;
            case (_, WorkCompleted completed):
                run.FinishStage(time, completed.IsSimulated);
                break;
            default:
                throw new UnreachableException($"{run.Stage.Name} cannot report {reported.GetType().Name}.");
        }

        return run;
    }
}
