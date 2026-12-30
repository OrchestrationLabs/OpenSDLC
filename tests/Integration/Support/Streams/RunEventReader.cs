using System.Net.Http.Headers;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using OpenSDLC.Api.Runs.Responses;

namespace OpenSDLC.IntegrationTests.Support.Streams;

/// <summary>Reads a run's event stream the way a browser does.</summary>
internal static class RunEventReader
{
    private const string EventStream = "text/event-stream";

    private const string HeartbeatEvent = "heartbeat";

    /// <summary>Connects, reads the given number of events and disconnects.</summary>
    public static async Task<IReadOnlyList<SseItem<ThreadEntryResponse>>> ReadAsync(
        HttpClient client, HttpRequestMessage request, int count, CancellationToken cancellation) =>
        await FollowAsync(client, request, cancellation).Take(count).ToListAsync(cancellation);

    /// <summary>Connects and reads entries until the stream ends or the caller stops. It leaves heartbeats out.</summary>
    public static IAsyncEnumerable<SseItem<ThreadEntryResponse>> FollowAsync(
        HttpClient client, HttpRequestMessage request, CancellationToken cancellation) =>
        FollowRawAsync(client, request, cancellation)
            .Where(one => one.EventType != HeartbeatEvent)
            .Select(ToEntry);

    /// <summary>Connects and reads every event as it was sent, heartbeats too.</summary>
    public static async IAsyncEnumerable<SseItem<string>> FollowRawAsync(
        HttpClient client, HttpRequestMessage request, [EnumeratorCancellation] CancellationToken cancellation)
    {
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(EventStream));
        using var response = await client.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellation);
        response.EnsureSuccessStatusCode();
        Assert.Equal(EventStream, response.Content.Headers.ContentType?.MediaType);
        await using var body = await response.Content.ReadAsStreamAsync(cancellation);

        await foreach (var one in SseParser.Create(body).EnumerateAsync(cancellation))
        {
            yield return one;
        }
    }

    private static SseItem<ThreadEntryResponse> ToEntry(SseItem<string> one) =>
        new(JsonSerializer.Deserialize<ThreadEntryResponse>(one.Data, JsonSerializerOptions.Web)!, one.EventType)
        {
            EventId = one.EventId,
        };
}
