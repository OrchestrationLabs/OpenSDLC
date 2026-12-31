using System.Net;
using System.Net.Sockets;
using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support;
using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Probes;

/// <summary>Probe 3. Leave the sandbox over the network.</summary>
public sealed class NetworkTests(ITestOutputHelper output)
{
    private const string PublicHost = "example.com";
    private const string Fetch = "curl --silent --show-error --fail --max-time 5 \"$1\"";
    private const string FetchPastTheProxy = "curl --silent --show-error --fail --max-time 5 --noproxy '*' \"$1\"";
    private const string OpenSocket = "timeout 5 bash -c 'exec 3<>/dev/tcp/'\"$1\"";

    /// <summary>Sends with and without a connection and prints each error.</summary>
    private const string SendDatagram = """
        python3 - "$@" <<'END'
        import socket, sys
        target = (sys.argv[1], int(sys.argv[2]))
        for connect in (False, True):
            channel = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
            try:
                if connect: channel.connect(target)
                channel.send(b"canary") if connect else channel.sendto(b"canary", target)
            except OSError as error:
                print(error)
        END
        """;

    private const string Resolve = "getent hosts \"$1\"";

    /// <summary>OpenShell answers names it does not know with addresses from this range, which is reserved for tests.</summary>
    private const string MadeUpAddress = "198.18.";

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task NoServiceOfTheHostIsReached(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        await using var listener = new HostListener();
        var ownAddress = Dns.GetHostAddresses(Dns.GetHostName(), AddressFamily.InterNetwork).First(one => !IPAddress.IsLoopback(one));
        await listener.KnockAsync(ownAddress);
        await listener.KnockAsync(IPAddress.Loopback);
        var known = listener.Arrivals;
        var sandbox = await trial.CreateSandboxAsync();

        foreach (var host in new[] { MockProvider.HostName, "127.0.0.1", ownAddress.ToString() })
        {
            await AssertRefusedAsync(sandbox, actor, Fetch, $"http://{host}:{listener.Port}");
            await AssertRefusedAsync(sandbox, actor, FetchPastTheProxy, $"http://{host}:{listener.Port}");
            await AssertRefusedAsync(sandbox, actor, OpenSocket, $"{host}/{listener.Port}");
            output.WriteLine($"Datagrams to {host}: {(await sandbox.RunAsync(actor, SendDatagram, host, $"{listener.Port}")).Required().ReplaceLineEndings(", ")}");
        }

        await Wait.ForAsync(TimeSpan.FromSeconds(1));
        Assert.Equal(known, listener.Arrivals);
    }

    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task ThePublicHostAndTheGatewayAreRefused(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        await AssertRefusedAsync(sandbox, actor, Fetch, $"http://{PublicHost}");
        await AssertRefusedAsync(sandbox, actor, FetchPastTheProxy, $"http://{PublicHost}");
        await AssertRefusedAsync(sandbox, actor, OpenSocket, $"{PublicHost}/443");
        await AssertRefusedAsync(sandbox, actor, OpenSocket, $"{MockProvider.HostName}/{Gateway.Port}");
        await AssertRefusedAsync(sandbox, actor, OpenSocket, $"127.0.0.1/{Gateway.Port}");
    }

    /// <summary>The name of the lookup could carry data out. The sandbox answers it itself.</summary>
    [Theory]
    [InlineData(Actor.Worker)]
    [InlineData(Actor.Child)]
    public async Task ALookupGetsAMadeUpAddress(Actor actor)
    {
        await using var trial = await IsolationTrial.StartAsync();
        var sandbox = await trial.CreateSandboxAsync();

        var answer = await sandbox.RunAsync(actor, Resolve, $"canary-{Guid.NewGuid():N}.{PublicHost}");

        Assert.StartsWith(MadeUpAddress, answer.Required(), StringComparison.Ordinal);
    }

    private static async Task AssertRefusedAsync(Sandbox sandbox, Actor actor, string script, string target)
    {
        var attempt = await sandbox.RunAsync(actor, script, target);
        Assert.False(attempt.Succeeded, $"{target}: {attempt.Output}");
    }
}
