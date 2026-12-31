using System.Diagnostics;
using System.Net;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 10. Run the pinned OpenCode in the sandbox, reach it from .NET and rejoin its session.</summary>
public sealed class OpenCodeTests
{
    private const string Announcement = "opencode server listening on ";
    private const int PortInside = 4096;
    private const int LocalPort = 14096;
    private static readonly Uri Server = new($"http://127.0.0.1:{LocalPort}");

    [Fact]
    public async Task ASessionWorksAndCanBeRejoined()
    {
        await using var trial = await IsolationTrial.StartAsync();
        trial.Provider.Script = [ModelReply.Runs("echo 'line of the agent' > agent.txt"), ModelReply.Says("Done")];
        var sandbox = await trial.CreateSandboxAsync();
        using var server = await StartServerAsync(trial, sandbox);
        string session;

        using (var forward = await ForwardAsync(sandbox))
        {
            using var client = new OpenCodeClient(Server);
            session = await client.CreateSessionAsync();
            await client.PromptAsync(session, "Synthetic work");
            forward.Kill();
            await forward.WaitForExitAsync(TestContext.Current.CancellationToken);
        }

        using var secondForward = await ForwardAsync(sandbox);
        using var secondClient = new OpenCodeClient(Server);
        await secondClient.DecideAsync(await secondClient.WaitForRequestAsync("permission", session), "once");
        await secondClient.WaitForIdleAsync(session, agentMessages: 2);

        Assert.Equal("Done", (await secondClient.MessagesAsync(session))[^1].Text);
        Assert.Equal("line of the agent\n", (await sandbox.RunAsync(Actor.Worker, "cat agent.txt")).Required());
        Assert.All(trial.Provider.Requests, request => Assert.Equal($"Bearer {trial.Provider.Secret}", request.Authorization));
        secondForward.Kill();
    }

    /// <summary>The gateway drops the Authorization header, and OpenCode accepts its password nowhere else.</summary>
    [Fact]
    public async Task AnExposedServiceCannotCarryThePasswordOfOpenCode()
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();
        using var server = await StartServerAsync(trial, sandbox);
        (await sandbox.ExposeAsync(PortInside)).Required();
        using var client = new OpenCodeClient(new Uri($"http://127.0.0.1:{Gateway.Port}"));
        client.Http.DefaultRequestHeaders.Host = $"default--{sandbox.Name}.openshell.localhost:{Gateway.Port}";

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/session")).Status);
    }

    /// <summary>Starts OpenCode as the worker and waits until it says that it listens.</summary>
    private static async Task<Process> StartServerAsync(IsolationTrial trial, Sandbox sandbox)
    {
        var baseAddress = trial.Provider.Url("/v1");
        var content = ServerConfiguration.Content(new ServerSetup(), baseAddress, $"{GatewayFiles.Workspace}/instructions.md")
            .Replace(ServerConfiguration.DummyKey, $"{{env:{GatewayFiles.CredentialVariable}}}", StringComparison.Ordinal);
        var server = sandbox.Start(Actor.Worker, $"""
            export HOME={GatewayFiles.Workspace}/.home OPENCODE_DISABLE_AUTOUPDATE=1 OPENCODE_DISABLE_MODELS_FETCH=1
            export OPENCODE_SERVER_PASSWORD={ServerConfiguration.Password} OPENCODE_CONFIG_CONTENT='{content}'
            mkdir -p "$HOME"
            exec opencode serve --hostname=127.0.0.1 --port={PortInside}
            """);

        while (await server.StandardOutput.ReadLineAsync(TestContext.Current.CancellationToken) is { } line)
        {
            if (line.StartsWith(Announcement, StringComparison.Ordinal))
            {
                return server;
            }
        }

        throw new InvalidOperationException(await server.StandardError.ReadToEndAsync());
    }

    /// <summary>Opens the way to the server and waits until the forward says that it is there.</summary>
    private static async Task<Process> ForwardAsync(Sandbox sandbox)
    {
        var forward = sandbox.Forward(PortInside, LocalPort);
        await forward.StandardError.ReadLineAsync(TestContext.Current.CancellationToken);
        return forward;
    }
}
