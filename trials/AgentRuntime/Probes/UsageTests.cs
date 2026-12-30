using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 7. Report token use and cost, also when the provider leaves them out.</summary>
public sealed class UsageTests
{
    [Fact]
    public async Task ReportedTokensAndConfiguredPricesReachTheMessage()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Done"));
        var message = await RunAsync(trial);

        Assert.Equal([60, 20, 40], Counts(message));
        Assert.Equal(0.0001m, message.Cost);
    }

    [Fact]
    public async Task MissingCountsLookLikeZeroTokensAndZeroCost()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Done") with { Usage = null });
        var message = await RunAsync(trial);

        Assert.Equal([0, 0, 0], Counts(message));
        Assert.Equal(0m, message.Cost);
        Assert.False(message.Tokens.TryGetProperty("total", out _));
    }

    [Fact]
    public async Task AModelWithoutAPriceCostsZero()
    {
        await using var trial = await Trial.StartAsync(new ServerSetup { KnowsPrice = false }, ModelReply.Says("Done"));
        var message = await RunAsync(trial);

        Assert.Equal([60, 20, 40], Counts(message));
        Assert.Equal(0m, message.Cost);
    }

    [Fact]
    public async Task ASessionWithoutATitleSpendsARequestThatItsTotalLeavesOut()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Done"));
        var session = await trial.Client.CreateSessionAsync(new { });
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.WaitForIdleAsync(session);
        await Wait.UntilAsync("the title is requested", () => trial.Model.Requests.Count == 2);
        await Wait.ForAsync(TimeSpan.FromSeconds(1));

        var tokens = (await trial.Client.GetAsync($"/session/{session}")).Json.GetProperty("tokens");

        Assert.Single(trial.Model.Turns);
        Assert.Equal(ModelReply.DefaultUsage.Completion, tokens.GetProperty("output").GetInt32());
    }

    private static async Task<SessionMessage> RunAsync(Trial trial)
    {
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.WaitForIdleAsync(session);
        return (await trial.Client.MessagesAsync(session))[^1];
    }

    /// <summary>The fresh input tokens, the output tokens and the cached input tokens.</summary>
    private static int[] Counts(SessionMessage message) =>
    [
        message.Tokens.GetProperty("input").GetInt32(),
        message.Tokens.GetProperty("output").GetInt32(),
        message.Tokens.GetProperty("cache").GetProperty("read").GetInt32(),
    ];
}
