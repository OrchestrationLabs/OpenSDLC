using System.Collections.Concurrent;
using System.Net.ServerSentEvents;
using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

/// <summary>One live connection to OpenCode's event stream. Disposing it disconnects the client.</summary>
internal sealed class EventFeed : IAsyncDisposable
{
    public const string Connected = "server.connected";
    public const string TextDelta = "message.part.delta";

    private readonly ConcurrentQueue<JsonElement> _events = new();
    private readonly CancellationTokenSource _connection = new();
    private readonly HttpResponseMessage _response;
    private readonly Task _reading;

    private EventFeed(HttpResponseMessage response)
    {
        _response = response;
        _reading = ReadAsync();
    }

    public IReadOnlyList<JsonElement> Events => [.. _events];

    /// <summary>The text that arrived piece by piece.</summary>
    public string Text => string.Concat(OfType(TextDelta).Select(one => one.GetProperty("properties").GetProperty("delta").GetString()));

    /// <summary>Connects and waits until OpenCode confirms it.</summary>
    public static async Task<EventFeed> OpenAsync(HttpClient http, string? lastEventId = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/event");

        if (lastEventId is not null)
        {
            request.Headers.Add("Last-Event-ID", lastEventId);
        }

        var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        var feed = new EventFeed(response);
        await Wait.UntilAsync("the event stream is open", () => feed.OfType(Connected).Any());
        return feed;
    }

    public IEnumerable<JsonElement> OfType(string type) =>
        _events.Where(one => one.GetProperty("type").GetString() == type);

    public async ValueTask DisposeAsync()
    {
        await _connection.CancelAsync();
        await _reading;
        _response.Dispose();
        _connection.Dispose();
    }

    private async Task ReadAsync()
    {
        try
        {
            await using var stream = await _response.Content.ReadAsStreamAsync(_connection.Token);

            await foreach (var item in SseParser.Create(stream).EnumerateAsync(_connection.Token))
            {
                _events.Enqueue(JsonSerializer.Deserialize<JsonElement>(item.Data));
            }
        }
        catch (Exception exception) when (exception is OperationCanceledException or IOException)
        {
            // The probe or the server closed the connection.
        }
    }
}
