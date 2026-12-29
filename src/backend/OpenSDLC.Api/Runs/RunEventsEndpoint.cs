using System.Globalization;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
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
    public const string Path = $"{RunEndpoints.Path}/{{id:guid}}/events";

    public const string LastEventIdHeader = "Last-Event-ID";

    internal static IEndpointRouteBuilder MapRunEvents(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(Path, StreamAsync);
        return endpoints;
    }

    private static async Task<Results<ServerSentEventsResult<ThreadEntryResponse>, NotFound>> StreamAsync(
        [AsParameters] EventStreamRequest request,
        IExecutionApi execution,
        IHostApplicationLifetime application,
        CancellationToken cancellation)
    {
        var entries = await execution.FollowAsync(new RunId(request.Id), request.Seen, CancellationToken.None);

        return entries is null
            ? TypedResults.NotFound()
            : TypedResults.ServerSentEvents(ReadAsync(entries, application.ApplicationStopping, cancellation));
    }

    /// <summary>Ends quietly when the client leaves or the application stops.</summary>
    private static async IAsyncEnumerable<SseItem<ThreadEntryResponse>> ReadAsync(
        IAsyncEnumerable<ThreadEntry> entries,
        CancellationToken stopping,
        [EnumeratorCancellation] CancellationToken cancellation)
    {
        using var ending = CancellationTokenSource.CreateLinkedTokenSource(stopping, cancellation);
        await using var reader = entries.GetAsyncEnumerator(ending.Token);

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
