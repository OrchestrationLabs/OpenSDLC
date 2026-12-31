using System.Text.Json;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

/// <summary>What a probe asks for when it creates a sandbox.</summary>
internal sealed record SandboxRequest
{
    private const long Megabyte = 1024 * 1024;

    /// <summary>The processors, as OpenShell writes them.</summary>
    public string Processors { get; init; } = "2";

    public string Memory { get; init; } = "2Gi";

    /// <summary>The size of the workspace and of /tmp. Null leaves both on the disk of the host.</summary>
    public int? DiskMegabytes { get; init; } = 256;

    public string Policy { get; init; } = GatewayFiles.Policy;

    /// <summary>Further options of the create command.</summary>
    public IReadOnlyList<string> Extra { get; init; } = [];

    /// <summary>The mounts in the format of the Docker driver. A build must run programs in the workspace, so it allows that.</summary>
    public string? Mounts() => DiskMegabytes is { } size
        ? JsonSerializer.Serialize(new
        {
            docker = new
            {
                mounts = new object[]
                {
                    new { type = "tmpfs", target = GatewayFiles.Workspace, size_bytes = size * Megabyte, mode = 0b111_111_111, options = new[] { "exec" } },
                    new { type = "tmpfs", target = "/tmp", size_bytes = size * Megabyte, mode = 0b111_111_111 },
                },
            },
        })
        : null;
}
