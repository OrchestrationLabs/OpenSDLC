using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Runs;

public sealed class RunRemovalTests(ApiFixture api) : IAsyncLifetime
{
    private const int StoredRuns = 100;

    private readonly WebApplicationFactory<Program> _server = api.StartApi();
    private HttpClient _client = null!;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private RunApi Runs => new(_client);

    public async ValueTask InitializeAsync() => _client = await _server.CreateSignedInClientAsync();

    [Fact]
    public async Task AFullStoreTakesANewRunAfterAFinishedOneIsRemoved()
    {
        var finished = await Runs.StartAndFinishAsync();
        for (var stored = 1; stored < StoredRuns; stored++)
        {
            await Runs.StartAsync(DemoRun.New());
        }

        using var full = await Runs.PostAsync(DemoRun.New());
        using var removed = await Runs.RemoveAsync(finished);
        using var started = await Runs.PostAsync(DemoRun.New());

        Assert.Equal(
            (HttpStatusCode.ServiceUnavailable, HttpStatusCode.NoContent, HttpStatusCode.OK),
            (full.StatusCode, removed.StatusCode, started.StatusCode));
    }

    [Fact]
    public async Task ARemovedRunIsGoneAndItsStreamEnds()
    {
        var run = await Runs.StartAndFinishAsync();
        await using var events = Runs.FollowAsync(run).GetAsyncEnumerator(Token);
        for (var read = 0; read < DemoRun.EntriesOfAFinishedRun; read++)
        {
            Assert.True(await events.MoveNextAsync());
        }

        using var removed = await Runs.RemoveAsync(run);

        Assert.False(await events.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10), Token));
        using var found = await _client.GetAsync(RunApi.Relative(RunApi.PathOf(run)), Token);
        using var repeated = await Runs.RemoveAsync(run);
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (found.StatusCode, repeated.StatusCode));
    }

    [Fact]
    public async Task ARunThatWaitsForItsApprovalIsKept()
    {
        var run = await Runs.StartWithAFinishedPlanAsync();

        using var refused = await Runs.RemoveAsync(run);

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(run, await Runs.FindAsync(run));
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _server.DisposeAsync();
    }
}
