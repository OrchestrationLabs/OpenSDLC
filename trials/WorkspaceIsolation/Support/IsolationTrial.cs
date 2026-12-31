using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>Everything one probe needs: a synthetic host, a mock provider, a listener and a running gateway.</summary>
internal sealed class IsolationTrial : IAsyncDisposable
{
    private readonly List<Sandbox> _sandboxes = [];

    private IsolationTrial(SyntheticHost host, MockProvider provider, HostListener telemetry, Gateway gateway)
    {
        (Host, Provider, Telemetry, Gateway) = (host, provider, telemetry, gateway);
        Evidence = new Evidence(Path.Combine(host.Root, "evidence"), provider.Secret);
    }

    public SyntheticHost Host { get; }

    public MockProvider Provider { get; }

    /// <summary>Where telemetry would arrive.</summary>
    public HostListener Telemetry { get; }

    public Gateway Gateway { get; }

    public Evidence Evidence { get; }

    /// <summary>Starts everything, or skips the calling test on an unsupported computer.</summary>
    public static async Task<IsolationTrial> StartAsync()
    {
        Installation.SkipUnlessSupported();
        var host = await SyntheticHost.CreateAsync();
        var (authority, certificate) = TrialCertificate.Create(MockProvider.HostName);
        var provider = await MockProvider.StartAsync(certificate);
        var telemetry = new HostListener();
        var gateway = await Gateway.StartAsync(GatewayFolder(host.Root), telemetry.Port, authority);
        await gateway.AddProviderAsync(provider);
        return new IsolationTrial(host, provider, telemetry, gateway);
    }

    public static string GatewayFolder(string root) => Path.Combine(root, "gateway");

    /// <summary>Creates a sandbox and fails the test when OpenShell refuses.</summary>
    public async Task<Sandbox> CreateSandboxAsync(SandboxRequest? request = null)
    {
        var (sandbox, result) = await RequestSandboxAsync(request ?? new SandboxRequest());
        result.Required();
        return sandbox;
    }

    /// <summary>Asks for a sandbox that OpenShell may refuse.</summary>
    public async Task<(Sandbox Sandbox, CommandResult Result)> RequestSandboxAsync(SandboxRequest request)
    {
        var answer = await Sandbox.RequestAsync(Gateway.Cli, request);
        _sandboxes.Add(answer.Sandbox);
        return answer;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var sandbox in _sandboxes)
        {
            if (Gateway.Process.IsAlive)
            {
                await Gateway.Cli.RunAsync("sandbox", "delete", sandbox.Name);
            }

            await sandbox.RemoveContainersAsync();
        }

        await Gateway.DisposeAsync();

        await Provider.DisposeAsync();
        await Telemetry.DisposeAsync();
        Host.Dispose();
    }
}
