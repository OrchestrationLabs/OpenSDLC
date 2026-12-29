using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Runs;

/// <summary>The Phase 0 demo over HTTP: question, answer, approval and a simulated patch, without any live agent.</summary>
public sealed class PlanApprovalEndpointTests : IAsyncDisposable
{
    private const int EntriesBeforeTheAnswer = 2;
    private const int EntriesOfAFinishedPlan = 5;
    private const int EntriesOfAFinishedRun = 9;

    private readonly WebApplicationFactory<Program> _server;
    private readonly HttpClient _client;
    private readonly RunApi _runs;

    public PlanApprovalEndpointTests(ApiFixture api)
    {
        _server = api.StartApi();
        _client = _server.CreateClient();
        _runs = new RunApi(_client);
    }

    [Fact]
    public async Task AnApprovedPlanLeadsToOneSimulatedPatch()
    {
        var planning = await StartWithAFinishedPlanAsync();

        using var approved = await _runs.ApproveAsync(planning, revision: 2);
        using var repeated = await _runs.ApproveAsync(planning, revision: 2);
        var thread = await _runs.ReadAsync(planning, EntriesOfAFinishedRun);
        var run = await ReadRunAsync(approved);

        Assert.Equal((planning.Id, "Implementation"), (run.Id, run.Stage.Name));
        Assert.Equal(run, await ReadRunAsync(repeated));
        Assert.Equal(
            [
                (ThreadEntryKind.PlanApproved, planning.Stage, false),
                (ThreadEntryKind.StageEntered, run.Stage, false),
                (ThreadEntryKind.Patch, run.Stage, true),
                (ThreadEntryKind.StageFinished, run.Stage, true),
            ],
            thread.Skip(EntriesOfAFinishedPlan).Select(entry => (entry.Kind, entry.Stage, entry.IsSimulated)));
    }

    [Fact]
    public async Task APlanCannotBeApprovedBeforeItIsFinished()
    {
        var run = await _runs.StartAsync(NewRun());
        await _runs.ReadAsync(run, EntriesBeforeTheAnswer);

        using var early = await _runs.ApproveAsync(run, revision: 1);

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
    }

    [Fact]
    public async Task AnotherRevisionOrStageIsRefused()
    {
        var run = await StartWithAFinishedPlanAsync();

        using var replaced = await _runs.ApproveAsync(run, revision: 1);
        using var unknown = await _runs.ApproveAsync(run with { Stage = run.Stage with { Id = Guid.NewGuid() } }, revision: 2);

        Assert.Equal((HttpStatusCode.Conflict, HttpStatusCode.NotFound), (replaced.StatusCode, unknown.StatusCode));
    }

    [Fact]
    public async Task AMessageForTheApprovedStageIsRefused()
    {
        var run = await StartWithAFinishedPlanAsync();
        using var approved = await _runs.ApproveAsync(run, revision: 2);

        using var late = await _runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), QuestionId: null, "Late"));

        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _server.DisposeAsync();
    }

    private static StartRunRequest NewRun() => new(Guid.NewGuid(), "Send one notification per event");

    private static async Task<RunResponse> ReadRunAsync(HttpResponseMessage response) =>
        (await response.EnsureSuccessStatusCode().Content
            .ReadFromJsonAsync<RunResponse>(TestContext.Current.CancellationToken))!;

    private async Task<RunResponse> StartWithAFinishedPlanAsync()
    {
        var run = await _runs.StartAsync(NewRun());
        var question = (await _runs.ReadAsync(run, EntriesBeforeTheAnswer))[^1].QuestionId;
        using var answer = await _runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), question, "Use the event id"));
        await _runs.ReadAsync(run, EntriesOfAFinishedPlan);
        return run;
    }
}
