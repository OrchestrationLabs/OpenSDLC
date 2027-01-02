using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Api.Runs;

/// <summary>Streams a run's conversation as server-sent events. Each event id is the entry's sequence.</summary>
public static class RunEventsEndpoint
{
    internal const string RunIdParameter = "id";

    public const string Path = $"{RunEndpoints.Path}/{{{RunIdParameter}:guid}}/events";

    public const string LastEventIdHeader = "Last-Event-ID";

    internal static IEndpointRouteBuilder MapRunEvents(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(Path, StreamAsync)
            .RequireRateLimiting(EventStreamLimit.Policy)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
        return endpoints;
    }

    private static async Task<Results<ServerSentEventsResult<ThreadEntryResponse?>, NotFound>> StreamAsync(
        [AsParameters] EventStreamRequest request, IExecutionApi execution, RunEventStream stream, HttpContext http)
    {
        var entries = await execution.FollowAsync(new RunId(request.Id), request.Seen, CancellationToken.None);

        return entries is null
            ? TypedResults.NotFound()
            : TypedResults.ServerSentEvents(stream.ReadAsync(entries, http));
    }
}
