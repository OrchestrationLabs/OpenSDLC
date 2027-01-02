using System.Diagnostics;
using System.Net.Sockets;
using OpenSDLC.Trials.AgentRuntime.Support;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

/// <summary>One OpenShell gateway on the host, with its own folder, certificates and database.</summary>
internal sealed class Gateway : IAsyncDisposable
{
    public const int Port = 17670;
    public const string ProviderName = "mock";

    private readonly string _folder;
    private readonly Process _process;

    private Gateway(string folder, OpenShellCli cli, Process process) => (_folder, Cli, _process) = (folder, cli, process);

    public OpenShellCli Cli { get; }

    public HostProcess Process => new(_process.Id, Installation.GatewayProgram);

    /// <summary>What the gateway wrote to its log.</summary>
    public string Log => File.ReadAllText(LogFile(_folder));

    /// <summary>Starts a gateway that knows one provider and trusts one more certificate authority.</summary>
    public static async Task<Gateway> StartAsync(string folder, int telemetryPort, string authority)
    {
        Directory.CreateDirectory(folder);
        var authorityFile = Path.Combine(folder, "authority.pem");
        var configuration = Path.Combine(folder, "gateway.toml");
        await File.WriteAllTextAsync(authorityFile, authority);
        await File.WriteAllTextAsync(configuration, GatewayFiles.Gateway(authorityFile));

        var cli = new OpenShellCli(folder, telemetryPort);
        var program = Path.Combine(Installation.Programs, Installation.GatewayProgram);
        string[] arguments = ["-c", "exec \"$0\" --config \"$1\" > \"$2\" 2>&1", program, configuration, LogFile(folder)];
        var gateway = new Gateway(folder, cli, System.Diagnostics.Process.Start(HostCommand.StartInfo("sh", arguments, cli.Environment))!);

        try
        {
            await gateway.WaitUntilReadyAsync();
            return gateway;
        }
        catch
        {
            await gateway.DisposeAsync();
            throw;
        }
    }

    /// <summary>Gives the gateway the credential and the endpoint where it may use it.</summary>
    public async Task AddProviderAsync(MockProvider provider)
    {
        var profile = Path.Combine(_folder, "provider.yaml");
        await File.WriteAllTextAsync(profile, GatewayFiles.Provider(provider.Port));
        (await Cli.RunAsync("profile", "import", "-f", profile)).Required();
        string[] create = ["provider", "create", "--name", ProviderName, "--type", GatewayFiles.ProviderType];
        (await Cli.RunWithCredentialAsync(provider.Secret, [.. create, "--credential", GatewayFiles.CredentialVariable])).Required();
    }

    public async ValueTask DisposeAsync()
    {
        if (!_process.HasExited)
        {
            _process.Kill(entireProcessTree: true);
            await _process.WaitForExitAsync();
        }

        _process.Dispose();
    }

    private static string LogFile(string folder) => Path.Combine(folder, "gateway.log");

    private async Task WaitUntilReadyAsync()
    {
        await Wait.UntilAsync("the gateway listens", ListensAsync);
        (await Cli.RunAsync("gateway", "add", $"https://127.0.0.1:{Port}", "--local", "--name", "trial")).Required();
        await Wait.UntilAsync("the gateway answers", async () => (await Cli.RunAsync("status")).Output.Contains("Connected", StringComparison.Ordinal));
    }

    private async Task<bool> ListensAsync()
    {
        if (_process.HasExited)
        {
            Assert.Fail($"The gateway ended: {Log}");
        }

        try
        {
            using var connection = new TcpClient();
            await connection.ConnectAsync("127.0.0.1", Port);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
