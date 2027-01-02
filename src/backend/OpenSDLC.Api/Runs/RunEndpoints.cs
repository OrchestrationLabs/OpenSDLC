using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Api.Runs;

/// <summary>Starts a run, reads it back, takes a person's messages and removes a finished run.</summary>
public static class RunEndpoints
{
    public const string Path = "/runs";

    internal const string RunIdParameter = "id";

    internal const string RunPath = $"{Path}/{{{RunIdParameter}:guid}}";

    internal const string StagePath = $"{RunPath}/stages/{{stageRunId:guid}}";

    private const string MessagesPath = $"{StagePath}/messages";

    private const string ObjectiveField = "objective";

    private const string TextField = "text";

    internal static IEndpointRouteBuilder MapRuns(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Path, StartAsync)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
        endpoints.MapGet(RunPath, FindAsync);
        endpoints.MapPost(MessagesPath, SendAsync)
            .ProducesProblem(StatusCodes.Status409Conflict);
        endpoints.MapDelete(RunPath, RemoveAsync).ProducesProblem(StatusCodes.Status409Conflict);
        return endpoints;
    }

    private static async Task<Results<Ok<RunResponse>, ValidationProblem, ProblemHttpResult>> StartAsync(
        StartRunRequest request, IExecutionApi execution, CancellationToken cancellation)
    {
        var result = await execution.StartAsync(new RunId(request.Id), request.Objective, cancellation);

        return result.Refusal switch
        {
            null => TypedResults.Ok(result.Value!.ToResponse()),
            StartRunRefusal.ObjectiveNotAllowed => TextProblem(ObjectiveField, execution.MaxTextLength),
            StartRunRefusal.IdAlreadyUsed => Conflict("Another run has this id. Start again with a new one."),
            StartRunRefusal.TooManyRuns => TypedResults.Problem(
                "The demo keeps no more runs. Open a finished run and remove it.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => throw new InvalidOperationException($"No message for the refusal '{result.Refusal}'."),
        };
    }

    private static async Task<Results<Ok<RunResponse>, NotFound>> FindAsync(
        Guid id, IExecutionApi execution, CancellationToken cancellation)
    {
        var run = await execution.FindAsync(new RunId(id), cancellation);

        return run is null ? TypedResults.NotFound() : TypedResults.Ok(run.ToResponse());
    }

    private static async Task<Results<Ok<ThreadEntryResponse>, ValidationProblem, NotFound, ProblemHttpResult>> SendAsync(
        [AsParameters] StageRoute route, SendMessageRequest request, IExecutionApi execution, CancellationToken cancellation)
    {
        var question = request.QuestionId is { } asked ? new QuestionId(asked) : (QuestionId?)null;
        var result = await execution.SendAsync(
            new SendMessage(new RunId(route.Id), new StageRunId(route.StageRunId), new MessageId(request.Id), question, request.Text),
            cancellation);

        return result.Refusal switch
        {
            null => TypedResults.Ok(result.Value!.ToResponse()),
            SendMessageRefusal.TextNotAllowed => TextProblem(TextField, execution.MaxTextLength),
            SendMessageRefusal.UnknownStage => TypedResults.NotFound(),
            SendMessageRefusal.StageLeft => Conflict("The card has left this stage. Write to its current stage."),
            SendMessageRefusal.QuestionNotOpen => Conflict("This question no longer waits for an answer."),
            SendMessageRefusal.IdAlreadyUsed => Conflict("Another message has this id. Send again with a new one."),
            SendMessageRefusal.TooManyMessages => Conflict("This stage holds no more notes."),
            _ => throw new InvalidOperationException($"No message for the refusal '{result.Refusal}'."),
        };
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> RemoveAsync(
        Guid id, IExecutionApi execution, CancellationToken cancellation)
    {
        var result = await execution.RemoveAsync(new RunId(id), cancellation);

        return result.Refusal switch
        {
            null => TypedResults.NoContent(),
            RemoveRunRefusal.UnknownRun => TypedResults.NotFound(),
            RemoveRunRefusal.NotFinished => Conflict("This run is not finished. Only a finished run can be removed."),
            _ => throw new InvalidOperationException($"No message for the refusal '{result.Refusal}'."),
        };
    }

    private static ProblemHttpResult Conflict(string detail) =>
        TypedResults.Problem(detail, statusCode: StatusCodes.Status409Conflict);

    private static ValidationProblem TextProblem(string field, int longest) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            [field] = [$"Write 1 to {longest} characters, without a NUL character."],
        });
}
