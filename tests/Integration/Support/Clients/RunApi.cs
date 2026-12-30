using System.Net.Http.Json;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Runs.Requests;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.IntegrationTests.Support.Streams;

namespace OpenSDLC.IntegrationTests.Support.Clients;

/// <summary>Calls the run endpoints the way the UI does.</summary>
internal sealed class RunApi(HttpClient http)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public static string PathOf(RunResponse run) => $"{RunEndpoints.Path}/{run.Id}";

    public static string EventsOf(RunResponse run) => $"{PathOf(run)}/events";

    public static Uri Relative(string path) => new(path, UriKind.Relative);

    public Task<HttpResponseMessage> PostAsync(StartRunRequest start) =>
        http.PostAsJsonAsync(Relative(RunEndpoints.Path), start, Token);

    public async Task<RunResponse> StartAsync(StartRunRequest start)
    {
        using var response = await PostAsync(start);
        return (await response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<RunResponse>(Token))!;
    }

    public Task<HttpResponseMessage> SendAsync(RunResponse run, SendMessageRequest message) =>
        http.PostAsJsonAsync(Relative($"{StageOf(run)}/messages"), message, Token);

    public Task<HttpResponseMessage> ApproveAsync(RunResponse run, int revision) =>
        http.PostAsJsonAsync(Relative($"{StageOf(run)}/approval"), new ApprovePlanRequest(revision), Token);

    public Task<HttpResponseMessage> RemoveAsync(RunResponse run) => http.DeleteAsync(Relative(PathOf(run)), Token);

    public async Task<RunResponse> FindAsync(RunResponse run) =>
        (await http.GetFromJsonAsync<RunResponse>(Relative(PathOf(run)), Token))!;

    /// <summary>Follows the conversation from its start until the stream ends.</summary>
    public async IAsyncEnumerable<ThreadEntryResponse> FollowAsync(RunResponse run)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, Relative(EventsOf(run)));
        await foreach (var one in RunEventReader.FollowAsync(http, request, Token))
        {
            yield return one.Data;
        }
    }

    /// <summary>Reads the given number of entries from the start of the conversation, and waits for them.</summary>
    public async Task<IReadOnlyList<ThreadEntryResponse>> ReadAsync(RunResponse run, int count) =>
        await FollowAsync(run).Take(count).ToListAsync(Token);

    private static string StageOf(RunResponse run) => $"{PathOf(run)}/stages/{run.Stage.Id}";
}
