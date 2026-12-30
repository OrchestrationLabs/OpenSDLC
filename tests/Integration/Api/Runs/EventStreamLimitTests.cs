using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Runs;

public sealed class EventStreamLimitTests(ApiFixture api) : IAsyncLifetime
{
    private const int StreamsPerRun = 10;

    private const int StreamsInTotal = 50;

    private readonly WebApplicationFactory<Program> _server = api.StartApi();
    private readonly List<HttpResponseMessage> _open = [];
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync() => _client = await _server.CreateSignedInClientAsync();

    [Fact]
    public async Task OneRunHasALimitThatAClosedStreamFrees()
    {
        var (run, other) = (await StartAsync(), await StartAsync());
        await OpenAsync(run, StreamsPerRun);

        Assert.Equal(HttpStatusCode.TooManyRequests, await TryAsync($"{run.Id}"));
        Assert.Equal(HttpStatusCode.TooManyRequests, await TryAsync($"{run.Id:B}".ToUpperInvariant()));
        Assert.Equal(HttpStatusCode.OK, await TryAsync($"{other.Id}"));

        _open[0].Dispose();
        await WaitForAsync(run, HttpStatusCode.OK);
    }

    [Fact]
    public async Task AllRunsTogetherHaveALimit()
    {
        for (var opened = 0; opened < StreamsInTotal; opened += StreamsPerRun)
        {
            await OpenAsync(await StartAsync(), StreamsPerRun);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, await TryAsync($"{(await StartAsync()).Id}"));
    }

    public async ValueTask DisposeAsync()
    {
        _open.ForEach(stream => stream.Dispose());
        _client.Dispose();
        await _server.DisposeAsync();
    }

    private Task<RunResponse> StartAsync() => new RunApi(_client).StartAsync(DemoRun.New());

    private async Task OpenAsync(RunResponse run, int streams)
    {
        for (var opened = 0; opened < streams; opened++)
        {
            _open.Add((await ConnectAsync($"{run.Id}")).EnsureSuccessStatusCode());
        }
    }

    private async Task<HttpStatusCode> TryAsync(string id)
    {
        using var response = await ConnectAsync(id);
        return response.StatusCode;
    }

    /// <summary>The server notices a closed connection a moment later.</summary>
    private async Task WaitForAsync(RunResponse run, HttpStatusCode expected)
    {
        while (await TryAsync($"{run.Id}") != expected)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(20), TestContext.Current.CancellationToken);
        }
    }

    private Task<HttpResponseMessage> ConnectAsync(string id) => _client.GetAsync(
        RunApi.Relative($"/runs/{id}/events"),
        HttpCompletionOption.ResponseHeadersRead,
        TestContext.Current.CancellationToken);
}
