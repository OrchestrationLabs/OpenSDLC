using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>The pinned version, the hosts it contacts and the switches that keep it local.</summary>
public sealed class IsolationTests
{
    private const string Registry = "registry.npmjs.org";
    private const string ModelList = "models.opencode.ai";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task OpenCodeAsksForTheseHostsAndNoOther(bool downloadsModels)
    {
        var setup = new ServerSetup { DownloadsModels = downloadsModels };
        await using var trial = await Trial.StartAsync(setup, ModelReply.Says("Done"));
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.WaitForIdleAsync(session);
        await Wait.UntilAsync("OpenCode asked the registry", () => trial.Proxy.Hosts.Contains(Registry));
        await Wait.ForAsync(TimeSpan.FromSeconds(3));

        Assert.Equal(downloadsModels ? [ModelList, Registry] : [Registry], trial.Proxy.Hosts);
    }

    [Fact]
    public async Task TheServerIsThePinnedVersionAndNeedsItsPassword()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));
        using var stranger = new HttpClient { BaseAddress = trial.Server.Address };

        var health = await trial.Client.GetAsync("/global/health");
        using var refused = await stranger.GetAsync("/session", TestContext.Current.CancellationToken);

        Assert.Equal(Installation.Version, health.Json.GetProperty("version").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
    }

    [Fact]
    public async Task SharingIsRefused()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));
        var session = await trial.Client.CreateSessionAsync();

        var reply = await trial.Client.PostAsync($"/session/{session}/share");

        Assert.Equal(HttpStatusCode.InternalServerError, reply.Status);
        Assert.DoesNotContain(trial.Proxy.Hosts, host => host != Registry);
    }

    [Fact]
    public async Task TheNewerApiIgnoresTheProviderListAndCannotWaitForASession()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Says("Unused"));
        var session = await trial.Client.CreateSessionAsync();

        var providers = (await trial.Client.GetAsync("/api/provider")).Json.GetProperty("data").EnumerateArray();
        var wait = await trial.Client.PostAsync($"/api/session/{session}/wait");

        Assert.Equal("opencode", Assert.Single(providers).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.ServiceUnavailable, wait.Status);
    }
}
