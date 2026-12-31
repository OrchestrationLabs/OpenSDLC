using System.Diagnostics;
using System.Globalization;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

/// <summary>One sandbox, driven through the command line and observed from the host.</summary>
internal sealed class Sandbox(OpenShellCli cli, string name)
{
    private const string Bash = "bash";

    public string Name { get; } = name;

    /// <summary>Asks for a sandbox under a new name. The result says whether OpenShell agreed.</summary>
    public static async Task<(Sandbox Sandbox, CommandResult Result)> RequestAsync(OpenShellCli cli, SandboxRequest request)
    {
        var sandbox = new Sandbox(cli, $"trial-{Guid.NewGuid().ToString("N")[..8]}");
        var policy = Path.Combine(cli.Environment["HOME"], $"{sandbox.Name}.yaml");
        await File.WriteAllTextAsync(policy, request.Policy);
        string[] create =
        [
            "sandbox", "create", "--name", sandbox.Name, "--detach", "--no-tty", "--provider", Gateway.ProviderName,
            "--policy", policy, "--cpu", request.Processors, "--memory", request.Memory,
        ];
        string[] mounts = request.Mounts() is { } json ? ["--driver-config-json", json] : [];
        return (sandbox, await cli.RunAsync([.. create, .. mounts, .. request.Extra]));
    }

    /// <summary>Runs a shell script in the workspace and waits for it.</summary>
    public Task<CommandResult> RunAsync(Actor actor, string script, params string[] arguments) =>
        cli.RunAsync([.. Execute(), .. Shell(actor, script, arguments)]);

    /// <summary>Runs a shell script with OpenShell's own time limit.</summary>
    public Task<CommandResult> RunForAsync(TimeSpan limit, Actor actor, string script) =>
        cli.RunAsync([.. Execute("--timeout", $"{limit.TotalSeconds:0}"), .. Shell(actor, script)]);

    /// <summary>Starts a shell script and returns while it runs.</summary>
    public Process Start(Actor actor, string script) => cli.Start([.. Execute(), .. Shell(actor, script)]);

    /// <summary>Opens a port on the loopback of the host that leads to a port inside the sandbox.</summary>
    public Process Forward(int port, int localPort) =>
        cli.Start("forward", "service", Name, "--target-port", $"{port}", "--local", $"127.0.0.1:{localPort}");

    public Task<CommandResult> ExposeAsync(int port) => cli.RunAsync("service", "expose", Name, $"{port}");

    /// <summary>Copies the files of a repository into the workspace, without its Git folder.</summary>
    public async Task UploadAsync(string repository) =>
        (await cli.RunAsync("sandbox", "upload", Name, repository, GatewayFiles.Workspace + "/")).Required();

    public Task<CommandResult> DownloadAsync(string source, string destination) =>
        cli.RunAsync("sandbox", "download", Name, source, destination);

    public async Task StopAsync() => (await cli.RunAsync("sandbox", "stop", Name)).Required();

    public async Task DeleteAsync() => (await cli.RunAsync("sandbox", "delete", Name)).Required();

    /// <summary>The containers of this sandbox, asked from Docker instead of OpenShell.</summary>
    public async Task<IReadOnlyList<string>> ContainersAsync(bool alsoStopped = false)
    {
        string[] stopped = alsoStopped ? ["--all"] : [];
        var ids = await HostCommand.RunAsync("docker", ["ps", "--quiet", .. stopped, "--filter", $"label=openshell.ai/sandbox-name={Name}"]);
        return ids.Required().Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }

    /// <summary>Every process in the sandbox, with its ID on the host.</summary>
    public async Task<IReadOnlyList<HostProcess>> ProcessesAsync()
    {
        var container = Assert.Single(await ContainersAsync());
        var table = (await HostCommand.RunAsync("docker", ["top", container, "-eo", "pid,args"])).Required();
        return [.. table.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(Parse)];
    }

    /// <summary>Removes containers and their volumes, also when no gateway runs any more.</summary>
    public async Task RemoveContainersAsync()
    {
        const string volumeNames = "{{range .Mounts}}{{if eq .Type \"volume\"}}{{println .Name}}{{end}}{{end}}";

        foreach (var container in await ContainersAsync(alsoStopped: true))
        {
            var volumes = await HostCommand.RunAsync("docker", ["inspect", "--format", volumeNames, container]);
            await HostCommand.RunAsync("docker", ["rm", "--force", container]);
            await HostCommand.RunAsync("docker", ["volume", "rm", .. volumes.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries)]);
        }
    }

    private static HostProcess Parse(string line)
    {
        var parts = line.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
        return new HostProcess(int.Parse(parts[0], CultureInfo.InvariantCulture), parts[1]);
    }

    private static string[] Shell(Actor actor, string script, params string[] arguments) => actor switch
    {
        Actor.Worker => [Bash, "-c", script, Bash, .. arguments],
        _ => [Bash, "-c", "setsid --wait bash -c \"$0\" bash \"$@\"; exit $?", script, .. arguments],
    };

    private string[] Execute(params string[] options) =>
        ["sandbox", "exec", "--name", Name, "--no-tty", "--no-login-shell", "--workdir", GatewayFiles.Workspace, .. options, "--"];
}
