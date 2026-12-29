using System.Net.Http.Headers;
using System.Net.ServerSentEvents;
using System.Text.Json;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Runs.Responses;

namespace OpenSDLC.IntegrationTests.Support.Streams;

/// <summary>Reads a run's event stream the way a browser does.</summary>
internal static class RunEventReader
{
    private const string EventStream = "text/event-stream";

    /// <summary>Connects, reads the given number of events and disconnects.</summary>
    public static async Task<IReadOnlyList<SseItem<ThreadEntryResponse>>> ReadAsync(
        HttpClient client, HttpRequestMessage request, int count, CancellationToken cancellation)
    {
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(EventStream));
        using var response = await client.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellation);
        response.EnsureSuccessStatusCode();
        Assert.Equal(EventStream, response.Content.Headers.ContentType?.MediaType);
        await using var body = await response.Content.ReadAsStreamAsync(cancellation);

        return await SseParser
            .Create(body, (_, data) => JsonSerializer.Deserialize<ThreadEntryResponse>(data, JsonSerializerOptions.Web)!)
            .EnumerateAsync(cancellation).Take(count).ToListAsync(cancellation);
    }
}
