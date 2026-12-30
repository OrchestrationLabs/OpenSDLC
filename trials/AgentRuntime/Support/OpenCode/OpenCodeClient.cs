using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

/// <summary>Calls the server API of OpenCode over HTTP, as a later adapter would.</summary>
internal sealed class OpenCodeClient : IDisposable
{
    public OpenCodeClient(Uri server)
    {
        var credentials = Encoding.UTF8.GetBytes($"{ServerConfiguration.UserName}:{ServerConfiguration.Password}");
        Http = new HttpClient { BaseAddress = server };
        Http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(credentials));
    }

    public HttpClient Http { get; }

    /// <summary>Creates a session. The body may hold permission rules or metadata.</summary>
    public async Task<string> CreateSessionAsync(object? body = null)
    {
        var reply = await PostAsync("/session", body ?? new { title = "Probe" });
        return reply.Json.GetProperty("id").GetString()!;
    }

    /// <summary>Sends a text and returns before the agent works on it.</summary>
    public Task<ServerReply> PromptAsync(string session, string text) =>
        PostAsync($"/session/{session}/prompt_async", new { parts = new[] { new { type = "text", text } } });

    public Task<ServerReply> AbortAsync(string session) => PostAsync($"/session/{session}/abort");

    public Task<ServerReply> AnswerAsync(string question, string answer) =>
        PostAsync($"/question/{question}/reply", new { answers = new[] { new[] { answer } } });

    public Task<ServerReply> DecideAsync(string permission, string reply) =>
        PostAsync($"/permission/{permission}/reply", new { reply });

    /// <summary>Lists the open requests of the session. The kind is "question" or "permission".</summary>
    public async Task<IReadOnlyList<JsonElement>> OpenRequestsAsync(string kind, string session) =>
        [.. (await GetAsync($"/{kind}")).Json.EnumerateArray().Where(one => one.GetProperty("sessionID").GetString() == session)];

    /// <summary>Waits for a question or a permission request and returns its ID.</summary>
    public async Task<string> WaitForRequestAsync(string kind, string session)
    {
        IReadOnlyList<JsonElement> open = [];
        await Wait.UntilAsync($"a {kind} is open", async () => (open = await OpenRequestsAsync(kind, session)).Count > 0);
        return open[0].GetProperty("id").GetString()!;
    }

    public async Task<IReadOnlyList<SessionMessage>> MessagesAsync(string session) =>
        [.. (await GetAsync($"/session/{session}/message")).Json.EnumerateArray().Select(one => new SessionMessage(one))];

    /// <summary>True while OpenCode says that it works on the session.</summary>
    public async Task<bool> IsBusyAsync(string session) =>
        (await GetAsync("/session/status")).Json.TryGetProperty(session, out _);

    /// <summary>Waits until the agent wrote this many messages and the session is idle.</summary>
    public Task WaitForIdleAsync(string session, int agentMessages = 1) =>
        Wait.UntilAsync("the session is idle", async () =>
            !await IsBusyAsync(session) && (await MessagesAsync(session)).Count(one => one.IsFromAgent) >= agentMessages);

    public async Task<ServerReply> GetAsync(string path) => await ReadAsync(await Http.GetAsync(path));

    public async Task<ServerReply> PostAsync(string path, object? body = null) =>
        await ReadAsync(await Http.PostAsJsonAsync(path, body ?? new { }));

    public void Dispose() => Http.Dispose();

    private static async Task<ServerReply> ReadAsync(HttpResponseMessage response)
    {
        using (response)
        {
            return new ServerReply(response.StatusCode, await response.Content.ReadAsStringAsync());
        }
    }
}
