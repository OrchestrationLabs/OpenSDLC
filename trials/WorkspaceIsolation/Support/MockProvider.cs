using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>A model provider on the loopback of the host. It writes down each request and the credential in it.</summary>
internal sealed class MockProvider : IAsyncDisposable
{
    /// <summary>The name under which a sandbox reaches the loopback of the host.</summary>
    public const string HostName = "host.openshell.internal";

    public const string ChatPath = "/v1/chat/completions";

    /// <summary>An approved path that answers with the credential it received.</summary>
    public const string EchoPath = "/v1/echo";

    /// <summary>A path that the provider serves and the sandbox may not use.</summary>
    public const string UnapprovedPath = "/v1/files";

    private readonly ConcurrentQueue<ProviderRequest> _requests = new();
    private readonly WebApplication _app;
    private int _turns;

    private MockProvider(WebApplication app) => _app = app;

    /// <summary>The replies to an agent in turn. The last one repeats.</summary>
    public IReadOnlyList<ModelReply> Script { get; set; } = [ModelReply.Says("Done")];

    /// <summary>The credential that only the gateway and this provider know.</summary>
    public string Secret { get; } = $"synthetic-secret-{Guid.NewGuid():N}";

    public int Port => new Uri(_app.Urls.Single()).Port;

    public IReadOnlyList<ProviderRequest> Requests => [.. _requests];

    public string Url(string path) => $"https://{HostName}:{Port}{path}";

    public static async Task<MockProvider> StartAsync(X509Certificate2 certificate)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseKestrelHttpsConfiguration();
        builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, listen => listen.UseHttps(certificate)));
        var app = builder.Build();
        var provider = new MockProvider(app);
        app.Use(provider.WriteDownAsync);
        app.MapPost(ChatPath, provider.ChatAsync);
        app.MapGet(EchoPath, (HttpContext context) => context.Request.Headers.Authorization.ToString());
        app.MapGet(UnapprovedPath, () => "served");
        await app.StartAsync();
        return provider;
    }

    public async ValueTask DisposeAsync()
    {
        using var now = new CancellationTokenSource(TimeSpan.Zero);
        await _app.StopAsync(now.Token);
        await _app.DisposeAsync();
    }

    private Task WriteDownAsync(HttpContext context, RequestDelegate next)
    {
        _requests.Enqueue(new ProviderRequest(context.Request.Path, context.Request.Headers.Authorization.ToString()));
        return next(context);
    }

    private async Task ChatAsync(HttpContext context)
    {
        using var body = await JsonDocument.ParseAsync(context.Request.Body, default, context.RequestAborted);
        var isTurn = new ModelRequest(body.RootElement).Tools.Count > 0;
        var reply = isTurn ? Script[Math.Min(Interlocked.Increment(ref _turns), Script.Count) - 1] : ModelReply.Says("Title");
        await new ModelStream(context).WriteAsync(reply);
    }
}
