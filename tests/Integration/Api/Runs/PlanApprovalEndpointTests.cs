using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Runs;

/// <summary>The Phase 0 demo over HTTP: question, answer, approval and a simulated patch, without any live agent.</summary>
public sealed class PlanApprovalEndpointTests(ApiFixture api) : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _server = api.StartApi();
    private HttpClient _client = null!;

    private RunApi Runs => new(_client);

    public async ValueTask InitializeAsync() => _client = await _server.CreateSignedInClientAsync();

    [Fact]
    public async Task AnApprovedPlanLeadsToOneSimulatedPatch()
    {
        var planning = await Runs.StartWithAFinishedPlanAsync();

        using var approved = await Runs.ApproveAsync(planning, revision: 2);
        using var repeated = await Runs.ApproveAsync(planning, revision: 2);
        var thread = await Runs.ReadAsync(planning, DemoRun.EntriesOfAFinishedRun);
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
            thread.Skip(DemoRun.EntriesOfAFinishedPlan).Select(entry => (entry.Kind, entry.Stage, entry.IsSimulated)));
    }

    [Fact]
    public async Task APlanCannotBeApprovedBeforeItIsFinished()
    {
        var run = await Runs.StartAsync(DemoRun.New());
        await Runs.ReadAsync(run, DemoRun.EntriesBeforeTheAnswer);

        using var early = await Runs.ApproveAsync(run, revision: 1);

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
    }

    [Fact]
    public async Task AnotherRevisionOrStageIsRefused()
    {
        var run = await Runs.StartWithAFinishedPlanAsync();

        using var replaced = await Runs.ApproveAsync(run, revision: 1);
        using var unknown = await Runs.ApproveAsync(run with { Stage = run.Stage with { Id = Guid.NewGuid() } }, revision: 2);

        Assert.Equal((HttpStatusCode.Conflict, HttpStatusCode.NotFound), (replaced.StatusCode, unknown.StatusCode));
    }

    [Fact]
    public async Task AMessageForTheApprovedStageIsRefused()
    {
        var run = await Runs.StartWithAFinishedPlanAsync();
        using var approved = await Runs.ApproveAsync(run, revision: 2);

        using var late = await Runs.SendAsync(run, new SendMessageRequest(Guid.NewGuid(), QuestionId: null, "Late"));

        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _server.DisposeAsync();
    }

    private static async Task<RunResponse> ReadRunAsync(HttpResponseMessage response) =>
        (await response.EnsureSuccessStatusCode().Content
            .ReadFromJsonAsync<RunResponse>(TestContext.Current.CancellationToken))!;
}
