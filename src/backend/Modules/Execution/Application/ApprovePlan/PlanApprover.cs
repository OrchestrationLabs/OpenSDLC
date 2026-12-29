using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.ApprovePlan;

/// <summary>Records an approval and gives the approved plan, as it is stored, to the agent once.</summary>
internal sealed class PlanApprover(IRunStore runs, IAgentDispatcher dispatcher, TimeProvider clock)
{
    public async Task<Result<RunDetails, ApprovePlanRefusal>> ApproveAsync(
        PlanApproval approval, CancellationToken cancellation)
    {
        var decided = await runs.UseAsync(approval.Run, run => Decide(run, approval), cancellation);

        if (decided is null)
        {
            return ApprovePlanRefusal.UnknownStage;
        }

        if (decided.Assignment is { } assignment)
        {
            dispatcher.Dispatch(approval.Run, assignment);
        }

        return decided.Result;
    }

    private DecidedApproval Decide(Run run, PlanApproval approval)
    {
        if (run.HasApproved(approval))
        {
            return new DecidedApproval(run.Describe(), Assignment: null);
        }

        var approved = run.Approve(
            approval,
            new StageRunId(Guid.CreateVersion7()),
            new OperationId(Guid.CreateVersion7()),
            clock.GetUtcNow());

        if (approved.Value is not { } plan)
        {
            return new DecidedApproval(approved.Refusal!.Value, Assignment: null);
        }

        var assignment = new PatchAssignment(
            run.Operation, run.Objective.Value, new ApprovedPlan(plan.Revision, plan.Text));
        return new DecidedApproval(run.Describe(), assignment);
    }
}
