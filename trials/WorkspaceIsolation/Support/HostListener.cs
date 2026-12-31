using System.Net;
using System.Net.Sockets;
using OpenSDLC.Trials.AgentRuntime.Support;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>A TCP and UDP service on the host that counts what reaches it. No sandbox may use it.</summary>
internal sealed class HostListener : IAsyncDisposable
{
    private readonly TcpListener _tcp = new(IPAddress.Any, 0);
    private readonly UdpClient _udp;
    private readonly Task _serving;
    private int _arrivals;

    public HostListener()
    {
        _tcp.Start();
        _udp = new UdpClient(new IPEndPoint(IPAddress.Any, Port));
        _serving = Task.WhenAll(CountConnectionsAsync(), CountDatagramsAsync());
    }

    public int Port => ((IPEndPoint)_tcp.LocalEndpoint).Port;

    /// <summary>The connections and datagrams so far.</summary>
    public int Arrivals => _arrivals;

    /// <summary>Connects and sends from the host, to prove that the service is there to be reached.</summary>
    public async Task KnockAsync(IPAddress address)
    {
        var before = _arrivals;
        using var connection = new TcpClient();
        await connection.ConnectAsync(address, Port);
        using var sender = new UdpClient();
        await sender.SendAsync("knock"u8.ToArray(), new IPEndPoint(address, Port));
        await Wait.UntilAsync("the listener counted both", () => _arrivals == before + 2);
    }

    public async ValueTask DisposeAsync()
    {
        _tcp.Stop();
        _udp.Dispose();
        await _serving;
        _tcp.Dispose();
    }

    private Task CountConnectionsAsync() => CountAsync(async () =>
    {
        using var connection = await _tcp.AcceptTcpClientAsync();
    });

    private Task CountDatagramsAsync() => CountAsync(async () => await _udp.ReceiveAsync());

    private async Task CountAsync(Func<Task> arrival)
    {
        try
        {
            while (true)
            {
                await arrival();
                Interlocked.Increment(ref _arrivals);
            }
        }
        catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
        {
            // The listener was stopped.
        }
    }
}
