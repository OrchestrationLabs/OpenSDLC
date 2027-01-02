using System.Diagnostics;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

/// <summary>The command line of OpenShell with a private home, so that it never sees the operator's own settings.</summary>
internal sealed class OpenShellCli
{
    /// <summary>The folder in the home where OpenShell keeps its keys.</summary>
    public const string StateFolder = "state";

    /// <summary>The discard port, on which nothing listens. For a command line whose telemetry no probe counts.</summary>
    public const int UnusedPort = 9;

    private const string TelemetrySwitch = "OPENSHELL_TELEMETRY_ENABLED";
    private const string TelemetryAddress = "OPENSHELL_TELEMETRY_ENDPOINT";

    private readonly string _program = Path.Combine(Installation.Programs, "openshell");

    /// <summary>Uses the folder of a gateway. Telemetry is off, and would go to the given port on loopback if it were not.</summary>
    public OpenShellCli(string folder, int telemetryPort)
    {
        Environment = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["PATH"] = "/usr/local/bin:/usr/bin:/bin",
            ["HOME"] = folder,
            ["XDG_STATE_HOME"] = Path.Combine(folder, StateFolder),
            ["XDG_CONFIG_HOME"] = Path.Combine(folder, "config"),
            [TelemetrySwitch] = "false",
            [TelemetryAddress] = $"http://127.0.0.1:{telemetryPort}/telemetry",
        };
    }

    /// <summary>The whole environment of the command line and the gateway.</summary>
    public IReadOnlyDictionary<string, string> Environment { get; }

    public Task<CommandResult> RunAsync(params string[] arguments) =>
        HostCommand.RunAsync(_program, arguments, Environment);

    /// <summary>Runs a command that needs the credential. The credential is not in its arguments.</summary>
    public Task<CommandResult> RunWithCredentialAsync(string secret, params string[] arguments) =>
        HostCommand.RunAsync(_program, arguments, new Dictionary<string, string>(Environment, StringComparer.Ordinal)
        {
            [GatewayFiles.CredentialVariable] = secret,
        });

    /// <summary>Starts a command that keeps running.</summary>
    public Process Start(params string[] arguments) =>
        Process.Start(HostCommand.StartInfo(_program, arguments, Environment))!;
}
