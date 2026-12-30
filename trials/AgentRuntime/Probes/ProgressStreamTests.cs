using System.Text.Json;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 1. Stream ordered progress, and reconnect.</summary>
public sealed class ProgressStreamTests
{
    private static readonly string[] Words = [.. Enumerable.Range(1, 12).Select(number => $"word{number} ")];
    private static readonly ModelReply Slow = ModelReply.Says(Words) with { Gap = TimeSpan.FromMilliseconds(150) };

    [Fact]
    public async Task TextArrivesInOrderWhileTheModelStillWrites()
    {
        await using var trial = await Trial.StartAsync(Slow);
        var session = await trial.Client.CreateSessionAsync();
        await using var feed = await EventFeed.OpenAsync(trial.Client.Http);

        await trial.Client.PromptAsync(session, "Synthetic work");
        await Wait.UntilAsync("some text arrived", () => feed.Text.Length > 0);
        var early = feed.Text;
        await Wait.UntilAsync("all text arrived", () => feed.Text == string.Concat(Words));

        Assert.True(early.Length < feed.Text.Length);
        var ids = feed.Events.Select(one => one.GetProperty("id").GetString()).ToList();
        Assert.Equal(ids.Order(StringComparer.Ordinal), ids);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AReconnectedClientGetsNoMissedEventFromTheStream(bool namesLastEvent)
    {
        await using var trial = await Trial.StartAsync(Slow);
        var session = await trial.Client.CreateSessionAsync();
        var first = await EventFeed.OpenAsync(trial.Client.Http);
        await trial.Client.PromptAsync(session, "Synthetic work");
        await Wait.UntilAsync("some text arrived", () => first.Text.Length > 0);
        await first.DisposeAsync();
        var last = first.Events[^1].GetProperty("id").GetString();
        await Wait.ForAsync(TimeSpan.FromMilliseconds(500));

        await using var second = await EventFeed.OpenAsync(trial.Client.Http, namesLastEvent ? last : null);
        await trial.Client.WaitForIdleAsync(session);

        Assert.Equal(EventFeed.Connected, second.Events[0].GetProperty("type").GetString());
        Assert.NotEqual(string.Concat(Words), first.Text + second.Text);
        Assert.EndsWith(second.Text, string.Concat(Words), StringComparison.Ordinal);
        Assert.Equal(string.Concat(Words).Trim(), (await trial.Client.MessagesAsync(session))[^1].Text.Trim());
    }

    [Fact]
    public async Task TheSyncHistoryReturnsMissedStepsWithoutGapsButNoTextPieces()
    {
        await using var trial = await Trial.StartAsync(Slow);
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.WaitForIdleAsync(session);

        var all = await HistoryAsync(trial, []);
        var missed = await HistoryAsync(trial, new Dictionary<string, int> { [session] = 3 });

        Assert.Equal(Enumerable.Range(0, all.Count), all.Select(Sequence));

        // OpenCode may still write a step after it reports the session as idle.
        Assert.True(missed.Count >= all.Count - 4);
        Assert.Equal(Enumerable.Range(4, missed.Count), missed.Select(Sequence));
        Assert.DoesNotContain(all, one => one.GetProperty("type").GetString()!.Contains("delta", StringComparison.Ordinal));
    }

    private static int Sequence(JsonElement one) => one.GetProperty("seq").GetInt32();

    private static async Task<IReadOnlyList<JsonElement>> HistoryAsync(Trial trial, Dictionary<string, int> known) =>
        [.. (await trial.Client.PostAsync("/sync/history", known)).Json.EnumerateArray()];
}
