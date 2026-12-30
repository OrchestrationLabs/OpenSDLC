using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace OpenSDLC.Trials.AgentRuntime.Support;

/// <summary>A proxy on loopback that writes down each host OpenCode asks for and refuses it.</summary>
internal sealed class RefusingProxy : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly ConcurrentQueue<string> _hosts = new();
    private readonly Task _serving;

    public RefusingProxy()
    {
        _listener.Start();
        _serving = ServeAsync();
    }

    public string Address => $"http://{_listener.LocalEndpoint}";

    /// <summary>The hosts asked for so far, each once.</summary>
    public IReadOnlyList<string> Hosts => [.. _hosts.Distinct().Order(StringComparer.Ordinal)];

    public async ValueTask DisposeAsync()
    {
        _listener.Stop();
        await _serving;
        _listener.Dispose();
    }

    private async Task ServeAsync()
    {
        try
        {
            while (true)
            {
                using var client = await _listener.AcceptTcpClientAsync();
                await RefuseAsync(client);
            }
        }
        catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
        {
            // The listener was stopped.
        }
    }

    private async Task RefuseAsync(TcpClient client)
    {
        try
        {
            using var reader = new StreamReader(client.GetStream());
            await using var writer = new StreamWriter(client.GetStream());

            // The first line reads: CONNECT host:443 HTTP/1.1
            var target = (await reader.ReadLineAsync())?.Split(' ').ElementAtOrDefault(1);
            _hosts.Enqueue(target?.Split(':')[0] ?? "unreadable");

            while (!string.IsNullOrEmpty(await reader.ReadLineAsync()))
            {
                // Skip the headers.
            }

            await writer.WriteAsync("HTTP/1.1 403 Forbidden\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
        }
        catch (IOException)
        {
            // OpenCode hung up first. The host is written down already.
        }
    }
}
