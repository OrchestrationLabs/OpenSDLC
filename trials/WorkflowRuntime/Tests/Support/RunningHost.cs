using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

/// <summary>A host inside the test process. Disposing it stops it in good order.</summary>
internal sealed class RunningHost : IAsyncDisposable
{
    private readonly IHost _host;

    private RunningHost(IHost host) => _host = host;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public IServiceProvider Services => _host.Services;

    public static async Task<RunningHost> StartAsync(
        TrialDatabase database, Action<IServiceCollection>? replace = null, bool ordered = false)
    {
        var host = TrialHost.Build(database.Connection, replace, ordered);
        await host.StartAsync(Token);
        return new RunningHost(host);
    }

    /// <summary>Puts the message in the durable queue, as the API would.</summary>
    public async Task SendAsync(object message)
    {
        await using var scope = _host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().PublishAsync(message);
    }

    /// <summary>Delivers the message now and waits until its handler ends. It fails when the handler fails.</summary>
    public async Task DeliverAsync(object message)
    {
        await using var scope = _host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().InvokeAsync(message, Token);
    }

    public async ValueTask DisposeAsync()
    {
        await _host.StopAsync(CancellationToken.None);
        _host.Dispose();
    }
}
