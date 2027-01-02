using System.Globalization;
using System.Net.ServerSentEvents;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Api.Runs;

/// <summary>Turns a run's conversation into server-sent events, with a heartbeat each time it stays quiet.</summary>
internal sealed class RunEventStream(EventStreamLifetime lifetime, TimeProvider clock)
{
    /// <summary>How long the stream stays quiet before a heartbeat. The UI repeats it as `HEARTBEAT_INTERVAL_MS`.</summary>
    public static readonly TimeSpan HeartbeatInterval = TimeSpan.FromSeconds(15);

    /// <summary>The event type of a heartbeat. The event has no data and no id.</summary>
    public const string HeartbeatEvent = "heartbeat";

    /// <summary>An empty comment. Browsers ignore it, and it opens the stream before there is an entry.</summary>
    private const string Opening = ":\n\n";

    /// <summary>Ends quietly when the lifetime of the stream or the conversation ends.</summary>
    public async IAsyncEnumerable<SseItem<ThreadEntryResponse?>> ReadAsync(
        IAsyncEnumerable<ThreadEntry> entries, HttpContext http)
    {
        using var ending = lifetime.EndOf(http);
        await using var reader = entries.GetAsyncEnumerator(ending.Token);
        await http.Response.WriteAsync(Opening, http.RequestAborted);
        var next = HasNextAsync(reader, ending.Token);

        try
        {
            while (true)
            {
                if (await IsQuietAsync(next))
                {
                    yield return new SseItem<ThreadEntryResponse?>(data: null, HeartbeatEvent);
                }
                else if (await next)
                {
                    yield return ToEvent(reader.Current.ToResponse());
                    next = HasNextAsync(reader, ending.Token);
                }
                else
                {
                    yield break;
                }
            }
        }
        finally
        {
            // The reader cannot be disposed while it still waits for an entry.
            await ending.CancelAsync();
            await next;
        }
    }

    /// <summary>Returns true when no entry and no end came within the interval.</summary>
    private async Task<bool> IsQuietAsync(Task next)
    {
        await next.WaitAsync(HeartbeatInterval, clock).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        return !next.IsCompleted;
    }

    private static SseItem<ThreadEntryResponse?> ToEvent(ThreadEntryResponse entry) =>
        new(entry) { EventId = entry.Sequence.ToString(CultureInfo.InvariantCulture) };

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
