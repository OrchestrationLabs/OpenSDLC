using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Streams;

namespace OpenSDLC.IntegrationTests.Api.Runs;

/// <summary>One conversation with the offline agent over HTTP.</summary>
public sealed class RunEndpointsTests(ApiFixture api) : IAsyncDisposable
{
    private const int EntriesBeforeTheAnswer = 2;
    private const int EntriesOfAFinishedStage = 5;

    private readonly WebApplicationFactory<Program> _server = api.StartApi();
    private HttpClient? _api;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private HttpClient Api => _api ??= _server.CreateClient();

    private RunApi Runs => new(Api);

    [Fact]
    public async Task AnAnswerLeadsToARevisedPlan()
    {
        var run = await Runs.StartAsync(NewRun());
        var asked = await QuestionAsync(run);

        using var response = await Runs.SendAsync(run, AnswerTo(asked, "Use PostgreSQL instead"));
        var thread = await Runs.ReadAsync(run, EntriesOfAFinishedStage);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            [
                ThreadEntryKind.Plan, ThreadEntryKind.Question, ThreadEntryKind.Answer, ThreadEntryKind.Plan,
                ThreadEntryKind.StageFinished,
            ],
            thread.Select(entry => entry.Kind));
        Assert.Equal([1, 2, 3, 4, 5], thread.Select(entry => entry.Sequence));
        Assert.Equal([true, true, false, true, true], thread.Select(entry => entry.IsSimulated));
        Assert.All(thread, entry => Assert.Equal(run.Stage, entry.Stage));
        Assert.Equal(2, thread[3].Revision);
        Assert.Contains("Use PostgreSQL instead", thread[3].Text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("?after=1", null, 2)]
    [InlineData("", "1", 2)]
    [InlineData("?after=0", "1", 2)]
    [InlineData("", null, 1)]
    public async Task AStreamContinuesAfterTheLastEntrySeen(string query, string? lastEventId, int expected)
    {
        var run = await Runs.StartAsync(NewRun());
        await QuestionAsync(run);
        using var request = new HttpRequestMessage(HttpMethod.Get, RunApi.Relative($"{RunApi.EventsOf(run)}{query}"));
        request.Headers.Add(RunEventsEndpoint.LastEventIdHeader, lastEventId is null ? [] : [lastEventId]);

        var next = Assert.Single(await RunEventReader.ReadAsync(Api, request, count: 1, Token));

        Assert.Equal(expected, next.Data.Sequence);
        Assert.Equal($"{expected}", next.EventId);
    }

    [Fact]
    public async Task ARepeatedStartReturnsTheSameRun()
    {
        var start = NewRun();

        var first = await Runs.StartAsync(start);
        var repeated = await Runs.StartAsync(start);
        using var other = await Runs.PostAsync(start with { Objective = "Something else" });

        Assert.Equal(first, repeated);
        Assert.Equal(HttpStatusCode.Conflict, other.StatusCode);
        Assert.Equal(first, await Api.GetFromJsonAsync<RunResponse>(RunApi.Relative(RunApi.PathOf(first)), Token));
    }

    [Fact]
    public async Task ARepeatedAnswerIsStoredOnceAndASecondOneIsRefused()
    {
        var run = await Runs.StartAsync(NewRun());
        var answer = AnswerTo(await QuestionAsync(run), "Use PostgreSQL");

        using var first = await Runs.SendAsync(run, answer);
        using var repeated = await Runs.SendAsync(run, answer);
        using var second = await Runs.SendAsync(run, answer with { Id = Guid.NewGuid() });

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (first.StatusCode, repeated.StatusCode));
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var thread = await Runs.ReadAsync(run, EntriesOfAFinishedStage);
        Assert.Single(thread, entry => entry.Kind == ThreadEntryKind.Answer);
    }

    [Fact]
    public async Task WritingApprovedOnlyAddsANote()
    {
        var run = await Runs.StartAsync(NewRun());
        var asked = await QuestionAsync(run);

        using var note = await Runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), QuestionId: null, "approved"));
        using var answer = await Runs.SendAsync(run, AnswerTo(asked, "Use PostgreSQL"));

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (note.StatusCode, answer.StatusCode));
        var thread = await Runs.ReadAsync(run, EntriesBeforeTheAnswer + 1);
        Assert.Equal(ThreadEntryKind.Note, thread[^1].Kind);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("a\0b")]
    public async Task TextThatIsNotAllowedIsRefused(string? text)
    {
        var run = await Runs.StartAsync(NewRun());

        using var start = await Runs.PostAsync(NewRun() with { Objective = text });
        using var message = await Runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), QuestionId: null, text));

        Assert.Equal((HttpStatusCode.BadRequest, HttpStatusCode.BadRequest), (start.StatusCode, message.StatusCode));
    }

    [Fact]
    public async Task AnOpenStreamEndsWhenTheApiStops()
    {
        var run = await Runs.StartAsync(NewRun());
        using var request = new HttpRequestMessage(HttpMethod.Get, RunApi.Relative(RunApi.EventsOf(run)));
        await using var events = RunEventReader.FollowAsync(Api, request, Token).GetAsyncEnumerator(Token);
        for (var read = 0; read < EntriesBeforeTheAnswer; read++)
        {
            Assert.True(await events.MoveNextAsync());
        }

        _server.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication();

        Assert.False(await events.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10), Token));
    }

    [Fact]
    public async Task AnUnknownRunOrStageIsNotFound()
    {
        var run = await Runs.StartAsync(NewRun());
        var unknown = run with { Id = Guid.NewGuid() };
        var note = new SendMessageRequest(Guid.NewGuid(), QuestionId: null, "Hello");

        using var read = await Api.GetAsync(RunApi.Relative(RunApi.PathOf(unknown)), Token);
        using var events = await Api.GetAsync(RunApi.Relative(RunApi.EventsOf(unknown)), Token);
        using var message = await Runs.SendAsync(unknown, note);
        using var stage = await Runs.SendAsync(run with { Stage = run.Stage with { Id = Guid.NewGuid() } }, note);

        Assert.All([read, events, message, stage], one => Assert.Equal(HttpStatusCode.NotFound, one.StatusCode));
    }

    public async ValueTask DisposeAsync()
    {
        _api?.Dispose();
        await _server.DisposeAsync();
    }

    private static StartRunRequest NewRun() => new(Guid.NewGuid(), "Send one notification per event");

    private static SendMessageRequest AnswerTo(ThreadEntryResponse asked, string text) =>
        new(Guid.NewGuid(), asked.QuestionId, text);

    private async Task<ThreadEntryResponse> QuestionAsync(RunResponse run) =>
        (await Runs.ReadAsync(run, EntriesBeforeTheAnswer))[^1];
}
