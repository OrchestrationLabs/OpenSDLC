using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Streams;
using OpenSDLC.Modules.Execution.Contracts;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.IntegrationTests.Api.Sessions;

/// <summary>
/// One test for each scenario of the operator session in <c>openspec/changes/authenticate-local-operator</c>.
/// <see cref="OneTimeLinkTests"/> holds the scenarios of the link.
/// </summary>
public sealed class OperatorSessionTests(ApiFixture api) : IAsyncLifetime
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly WebApplicationFactory<Program> _server = api.StartApi();
    private HttpClient _client = null!;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private RunApi Runs => new(_client);

    public async ValueTask InitializeAsync() => _client = await _server.CreateSignedInClientAsync();

    [Fact]
    public async Task AnAnonymousWriteStartsNoRun()
    {
        using var anonymous = _server.CreatePageClient();
        var start = DemoRun.New();

        using var refused = await new RunApi(anonymous).PostAsync(start);
        using var run = await _client.GetAsync(RunApi.Relative($"/runs/{start.Id}"), Token);

        Assert.Equal((HttpStatusCode.Unauthorized, HttpStatusCode.NotFound), (refused.StatusCode, run.StatusCode));
    }

    [Theory]
    [InlineData(OperatorClients.OriginHeader, "http://attacker.example")]
    [InlineData(OperatorClients.OriginHeader, "http://localhost:3000")]
    [InlineData(OperatorClients.OriginHeader, "https://localhost")]
    [InlineData(OperatorClients.OriginHeader, "null")]
    [InlineData(OperatorClients.OriginHeader, null)]
    [InlineData(OperatorClients.CsrfHeader, "made-up")]
    [InlineData(OperatorClients.CsrfHeader, null)]
    public async Task ASignedInWriteWithoutTheOwnOriginOrTokenChangesNothing(string header, string? value)
    {
        var run = await Runs.StartWithAFinishedPlanAsync();
        _client.DefaultRequestHeaders.Remove(header);
        _client.DefaultRequestHeaders.Add(header, value is null ? [] : [value]);

        using var refused = await Runs.ApproveAsync(run, DemoRun.FinishedRevision);

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(nameof(StageName.Planning), (await Runs.FindAsync(run)).Stage.Name);
    }

    [Fact]
    public async Task SigningOutClosesOpenStreamsAndRefusesTheOldCookieAndToken()
    {
        using var browser = _server.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        browser.DefaultRequestHeaders.Add(OperatorClients.OriginHeader, OperatorClients.OwnOrigin);
        using var signedIn = await browser.SignInAsync();
        browser.DefaultRequestHeaders.Add(
            "Cookie", signedIn.Headers.GetValues("Set-Cookie").Select(cookie => cookie.Split(';')[0]));
        var oldToken = await browser.UseTokenOfAsync(signedIn);
        var runs = new RunApi(browser);
        var run = await runs.StartWithAFinishedPlanAsync();
        await using var board = await OpenAsync(browser, run);
        await using var thread = await OpenAsync(browser, run);

        using var signedOut = await browser.DeleteAsync(OperatorClients.Session, Token);

        Assert.Equal(HttpStatusCode.NoContent, signedOut.StatusCode);
        Assert.False(await EndsAsync(board));
        Assert.False(await EndsAsync(thread));
        using var read = await browser.GetAsync(RunApi.Relative(RunApi.PathOf(run)), Token);
        using var stream = await browser.GetAsync(RunApi.Relative(RunApi.EventsOf(run)), Token);
        using var write = await runs.ApproveAsync(run, DemoRun.FinishedRevision);
        Assert.All([read, stream, write], one => Assert.Equal(HttpStatusCode.Unauthorized, one.StatusCode));

        _client.DefaultRequestHeaders.Remove(OperatorClients.CsrfHeader);
        _client.DefaultRequestHeaders.Add(OperatorClients.CsrfHeader, oldToken);
        using var otherSession = await Runs.ApproveAsync(run, DemoRun.FinishedRevision);
        Assert.Equal(HttpStatusCode.Forbidden, otherSession.StatusCode);
    }

    [Fact]
    public async Task ADecisionAfterRevocationIsRefusedAndWaitsForTheNextSession()
    {
        var run = await Runs.StartWithAFinishedPlanAsync();
        using var signedOut = await _client.DeleteAsync(OperatorClients.Session, Token);

        using var refused = await Runs.ApproveAsync(run, DemoRun.FinishedRevision);

        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
        using var again = await _server.CreateSignedInClientAsync();
        var runs = new RunApi(again);
        Assert.Equal(run, await runs.FindAsync(run));
        using var approved = await runs.ApproveAsync(run, DemoRun.FinishedRevision);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
    }

    [Fact]
    public async Task ADecisionIsRecordedUnderTheOperatorId()
    {
        var run = await Runs.StartWithAFinishedPlanAsync();

        using var approved = await Runs.ApproveAsync(run, DemoRun.FinishedRevision);

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        var entries = await _server.Services.GetRequiredService<IExecutionApi>()
            .FollowAsync(new RunId(run.Id), after: DemoRun.EntriesOfAFinishedPlan, Token);
        var decision = Assert.IsType<PlanApprovedEntry>(await entries!.FirstAsync(Token));
        Assert.Equal((DemoRun.FinishedRevision, new OperatorId("local-operator")), (decision.Revision, decision.Operator));
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _server.DisposeAsync();
    }

    /// <summary>Opens a stream and reads the finished plan, so that the stream then waits.</summary>
    private static async Task<IAsyncEnumerator<ThreadEntryResponse>> OpenAsync(HttpClient client, RunResponse run)
    {
        var events = new RunApi(client).FollowAsync(run).GetAsyncEnumerator(Token);
        for (var read = 0; read < DemoRun.EntriesOfAFinishedPlan; read++)
        {
            Assert.True(await events.MoveNextAsync());
        }

        return events;
    }

    private static Task<bool> EndsAsync(IAsyncEnumerator<ThreadEntryResponse> events) =>
        events.MoveNextAsync().AsTask().WaitAsync(Patience, Token);
}
