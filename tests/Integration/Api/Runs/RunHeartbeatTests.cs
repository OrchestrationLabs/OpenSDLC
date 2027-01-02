using System.Net.ServerSentEvents;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fakes;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Streams;

namespace OpenSDLC.IntegrationTests.Api.Runs;

/// <summary>A stream on which nothing happens, timed by a clock that the test moves.</summary>
public sealed class RunHeartbeatTests : IAsyncLifetime
{
    private const string Heartbeat = "heartbeat";

    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly ManualClock _clock = new();
    private readonly WebApplicationFactory<Program> _server;
    private HttpClient _client = null!;

    public RunHeartbeatTests(ApiFixture api) =>
        _server = api.StartApi(services => services.AddSingleton<TimeProvider>(_clock));

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private RunApi Runs => new(_client);

    public async ValueTask InitializeAsync() => _client = await _server.CreateSignedInClientAsync();

    [Fact]
    public async Task AQuietStreamSendsHeartbeatsThatAreNoEntries()
    {
        var run = await Runs.StartAsync(DemoRun.New());
        await using var events = Follow(run);
        await ReadEntriesAsync(events, DemoRun.EntriesBeforeTheAnswer);

        for (var sent = 0; sent < 2; sent++)
        {
            var beat = await NextAfterSilenceAsync(events);
            Assert.Equal((Heartbeat, string.Empty, null), (beat.EventType, beat.Data, beat.EventId));
        }

        using var note = await Runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), QuestionId: null, "Hello"));
        Assert.True(await events.MoveNextAsync());
        Assert.Equal($"{DemoRun.EntriesBeforeTheAnswer + 1}", events.Current.EventId);
    }

    [Theory]
    [InlineData("the operator signs out")]
    [InlineData("the session expires")]
    [InlineData("the run is removed")]
    [InlineData("the API stops")]
    public async Task AStreamThatSentAHeartbeatStillClosesWhen(string end)
    {
        var run = await Runs.StartAndFinishAsync();
        await using var events = Follow(run);
        await ReadEntriesAsync(events, DemoRun.EntriesOfAFinishedRun);
        await NextAfterSilenceAsync(events);

        await BringAboutAsync(end, run);

        Assert.True(await EndsAsync(events).WaitAsync(Patience, Token));
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _server.DisposeAsync();
    }

    private async Task BringAboutAsync(string end, RunResponse run)
    {
        switch (end)
        {
            case "the operator signs out":
            {
                using var response = await _client.DeleteAsync(OperatorClients.Session, Token);
                break;
            }

            case "the session expires":
                _clock.Advance(SessionLifetime);
                break;
            case "the run is removed":
            {
                using var response = await Runs.RemoveAsync(run);
                break;
            }

            case "the API stops":
                _server.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(end), end, "Unknown end.");
        }
    }

    private IAsyncEnumerator<SseItem<string>> Follow(RunResponse run) => RunEventReader
        .FollowRawAsync(_client, new HttpRequestMessage(HttpMethod.Get, RunApi.Relative(RunApi.EventsOf(run))), Token)
        .GetAsyncEnumerator(Token);

    private static async Task ReadEntriesAsync(IAsyncEnumerator<SseItem<string>> events, int count)
    {
        for (var read = 0; read < count; read++)
        {
            Assert.True(await events.MoveNextAsync());
        }
    }

    /// <summary>Moves the clock until the next event arrives. The server may start its timer a moment later.</summary>
    private async Task<SseItem<string>> NextAfterSilenceAsync(IAsyncEnumerator<SseItem<string>> events)
    {
        var next = events.MoveNextAsync().AsTask();
        while (!next.IsCompleted)
        {
            _clock.Advance(Interval);
            await Task.Delay(TimeSpan.FromMilliseconds(20), Token);
        }

        Assert.True(await next);
        return events.Current;
    }

    /// <summary>Returns true when only heartbeats come before the end.</summary>
    private static async Task<bool> EndsAsync(IAsyncEnumerator<SseItem<string>> events)
    {
        while (await events.MoveNextAsync())
        {
            Assert.Equal(Heartbeat, events.Current.EventType);
        }

        return true;
    }
}
