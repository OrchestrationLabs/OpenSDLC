using System.Collections.Concurrent;
using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

/// <summary>A model provider on loopback that plays a script. It speaks the OpenAI-compatible protocol.</summary>
internal sealed class FakeModelServer : IAsyncDisposable
{
    /// <summary>What the fake answers when OpenCode asks for a title or a summary.</summary>
    public const string Summary = "SCRIPTED-SUMMARY";

    private const string Path = "/v1/chat/completions";

    private readonly ConcurrentQueue<ModelRequest> _requests = new();
    private readonly WebApplication _app;
    private readonly Func<int, ModelReply> _script;
    private int _turns;

    private FakeModelServer(WebApplication app, Func<int, ModelReply> script) => (_app, _script) = (app, script);

    public string Address => $"{_app.Urls.Single()}/v1";

    /// <summary>Every request so far, in order of arrival.</summary>
    public IReadOnlyList<ModelRequest> Requests => [.. _requests];

    /// <summary>The requests that offer tools, so without titles and summaries.</summary>
    public IReadOnlyList<ModelRequest> Turns => [.. _requests.Where(request => request.Tools.Count > 0)];

    /// <summary>Starts a fake whose script picks the reply by the number of the turn, from 0.</summary>
    public static async Task<FakeModelServer> StartAsync(Func<int, ModelReply> script)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        var app = builder.Build();
        app.Urls.Add("http://127.0.0.1:0");
        var server = new FakeModelServer(app, script);
        app.MapPost(Path, server.ReplyAsync);
        await app.StartAsync();
        return server;
    }

    public async ValueTask DisposeAsync()
    {
        using var now = new CancellationTokenSource(TimeSpan.Zero);
        await _app.StopAsync(now.Token);
        await _app.DisposeAsync();
    }

    private async Task ReplyAsync(HttpContext context)
    {
        try
        {
            using var body = await JsonDocument.ParseAsync(context.Request.Body, default, context.RequestAborted);
            var request = new ModelRequest(body.RootElement.Clone());
            _requests.Enqueue(request);
            var reply = request.Tools.Count == 0 ? ModelReply.Says(Summary) : _script(Interlocked.Increment(ref _turns) - 1);
            await new ModelStream(context).WriteAsync(reply);
        }
        catch (Exception exception) when (exception is OperationCanceledException or IOException)
        {
            // OpenCode closed the connection.
        }
    }
}
