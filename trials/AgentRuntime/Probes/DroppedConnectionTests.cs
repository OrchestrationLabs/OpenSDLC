using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 7. How many paid requests a failing provider causes.</summary>
public sealed class DroppedConnectionTests(ITestOutputHelper output)
{
    private const int Limit = 5;

    [Theory]
    [InlineData(null)]
    [InlineData(Limit)]
    public async Task AStreamThatEndsEarlyIsRequestedAgainAtOnceAndWithoutALimit(int? steps)
    {
        await using var trial = await Trial.StartAsync(
            new ServerSetup { Steps = steps }, ModelReply.Says("Partial") with { End = ReplyEnding.WithoutFinish });
        Assert.Equal(steps, await ConfiguredStepsAsync(trial));
        var session = await StartAsync(trial);
        await Wait.ForAsync(TimeSpan.FromSeconds(6));
        var requests = trial.Model.Turns.Count;
        Assert.Equal("busy", await StatusAsync(trial, session));

        await trial.Client.AbortAsync(session);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));
        var afterAbort = trial.Model.Turns.Count;
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        output.WriteLine($"{requests} requests in 6 seconds");
        Assert.True(requests > 4 * Limit, $"{requests} requests");
        Assert.Equal(afterAbort, trial.Model.Turns.Count);
        var first = (await trial.Client.MessagesAsync(session)).First(one => one.IsFromAgent);
        Assert.Equal(("unknown", null), (first.Finish, first.Error));
    }

    [Fact]
    public async Task ACutConnectionIsRetriedAfterAWaitThatTheStatusShows()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Partial") with { End = ReplyEnding.Cut });
        var session = await StartAsync(trial);

        await Wait.UntilAsync("a second attempt was made", () => trial.Model.Turns.Count == 2);
        await Wait.UntilAsync("OpenCode waits again", async () => await StatusAsync(trial, session) == "retry");
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        Assert.Equal(2, trial.Model.Turns.Count);
    }

    [Theory]
    [InlineData(StatusCodes.Status429TooManyRequests, 6)]
    [InlineData(StatusCodes.Status500InternalServerError, 6)]
    [InlineData(StatusCodes.Status401Unauthorized, 1)]
    [InlineData(StatusCodes.Status402PaymentRequired, 1)]
    public async Task AnErrorStatusEndsTheTurnAfterThisManyRequests(int status, int requests)
    {
        var refusal = ModelReply.Refuses(status) with { RetryAfter = TimeSpan.FromMilliseconds(1) };
        await using var trial = await Trial.StartAsync(refusal);
        var session = await StartAsync(trial);

        await Wait.UntilAsync("the turn failed", async () =>
            (await trial.Client.MessagesAsync(session)).Any(one => one.Error == "APIError"));
        await Wait.ForAsync(TimeSpan.FromSeconds(2));

        Assert.Equal(requests, trial.Model.Turns.Count);
        Assert.False(await trial.Client.IsBusyAsync(session));
    }

    private static async Task<string> StartAsync(Trial trial)
    {
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        return session;
    }

    private static async Task<string?> StatusAsync(Trial trial, string session)
    {
        var all = (await trial.Client.GetAsync("/session/status")).Json;
        return all.TryGetProperty(session, out var status) ? status.GetProperty("type").GetString() : null;
    }

    /// <summary>Reads the limit back from OpenCode, so that the probe knows it was taken over.</summary>
    private static async Task<int?> ConfiguredStepsAsync(Trial trial)
    {
        var agents = (await trial.Client.GetAsync("/agent")).Json.EnumerateArray();
        var agent = agents.Single(one => one.GetProperty("name").GetString() == ServerConfiguration.Agent);
        return agent.TryGetProperty("steps", out var steps) ? steps.GetInt32() : null;
    }
}
