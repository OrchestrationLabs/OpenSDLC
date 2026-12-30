using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Api.Sessions;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Api.Runs;

/// <summary>Takes a person's approval of a plan. No message does this.</summary>
public static class PlanApprovalEndpoint
{
    public const string Path = $"{RunEndpoints.Path}/{{id:guid}}/stages/{{stageRunId:guid}}/approval";

    internal static IEndpointRouteBuilder MapPlanApproval(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Path, ApproveAsync).ProducesProblem(StatusCodes.Status409Conflict);
        return endpoints;
    }

    private static async Task<Results<Ok<RunResponse>, NotFound, ProblemHttpResult>> ApproveAsync(
        [AsParameters] StageRoute route, ApprovePlanRequest request, IExecutionApi execution, HttpContext http)
    {
        var approval = new PlanApproval(
            new RunId(route.Id),
            new StageRunId(route.StageRunId),
            request.Revision,
            new OperatorId(http.User.FindOperatorId()!));
        var result = await execution.ApproveAsync(approval, http.RequestAborted);

        return result.Refusal switch
        {
            null => TypedResults.Ok(result.Value!.ToResponse()),
            ApprovePlanRefusal.UnknownStage => TypedResults.NotFound(),
            ApprovePlanRefusal.NoPlanWaiting => Conflict("No plan waits for approval in this stage."),
            ApprovePlanRefusal.OtherRevision => Conflict("Another plan revision waits for approval. Read it first."),
            _ => throw new InvalidOperationException($"No message for the refusal '{result.Refusal}'."),
        };
    }

    private static ProblemHttpResult Conflict(string detail) =>
        TypedResults.Problem(detail, statusCode: StatusCodes.Status409Conflict);
}
