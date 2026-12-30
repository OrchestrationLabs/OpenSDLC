using System.Globalization;
using System.Net.ServerSentEvents;
using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Api.Runs;

/// <summary>Streams a run's conversation as server-sent events. Each event id is the entry's sequence.</summary>
public static class RunEventsEndpoint
{
    internal const string RunIdParameter = "id";

    public const string Path = $"{RunEndpoints.Path}/{{{RunIdParameter}:guid}}/events";

    public const string LastEventIdHeader = "Last-Event-ID";

    /// <summary>An empty comment. Browsers ignore it, and it opens the stream before there is an entry.</summary>
    private const string Opening = ":\n\n";

    internal static IEndpointRouteBuilder MapRunEvents(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(Path, StreamAsync)
            .RequireRateLimiting(EventStreamLimit.Policy)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
        return endpoints;
    }

    private static async Task<Results<ServerSentEventsResult<ThreadEntryResponse>, NotFound>> StreamAsync(
        [AsParameters] EventStreamRequest request,
        IExecutionApi execution,
        EventStreamLifetime lifetime,
        HttpContext http)
    {
        var entries = await execution.FollowAsync(new RunId(request.Id), request.Seen, CancellationToken.None);

        return entries is null
            ? TypedResults.NotFound()
            : TypedResults.ServerSentEvents(ReadAsync(entries, lifetime, http));
    }

    /// <summary>Ends quietly when the lifetime of the stream or the conversation ends.</summary>
    private static async IAsyncEnumerable<SseItem<ThreadEntryResponse>> ReadAsync(
        IAsyncEnumerable<ThreadEntry> entries, EventStreamLifetime lifetime, HttpContext http)
    {
        using var ending = lifetime.EndOf(http);
        await using var reader = entries.GetAsyncEnumerator(ending.Token);
        await http.Response.WriteAsync(Opening, http.RequestAborted);

        while (await HasNextAsync(reader, ending.Token))
        {
            var entry = reader.Current.ToResponse();
            yield return new SseItem<ThreadEntryResponse>(entry)
            {
                EventId = entry.Sequence.ToString(CultureInfo.InvariantCulture),
            };
        }
    }

    private static async Task<bool> HasNextAsync(IAsyncEnumerator<ThreadEntry> reader, CancellationToken ending)
    {
        try
        {
            return await reader.MoveNextAsync();
        }
        catch (OperationCanceledException) when (ending.IsCancellationRequested)
        {
            return false;
        }
    }
}
