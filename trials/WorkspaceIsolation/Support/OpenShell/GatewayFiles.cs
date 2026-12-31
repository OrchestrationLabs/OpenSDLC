namespace OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

/// <summary>The three files that configure OpenShell: the gateway, the provider and the policy of a sandbox.</summary>
internal static class GatewayFiles
{
    public const string Workspace = "/sandbox/work";
    public const string CredentialVariable = "MODEL_API_KEY";
    public const string ProviderType = "mock-model";
    public const int ProcessLimit = 128;

    /// <summary>Allows mounts chosen per sandbox, because only a sized mount limits the disk.</summary>
    public static string Gateway(string authorityFile) => $"""
        [openshell]
        version = 2

        [openshell.gateway]
        compute_driver = "docker"

        [openshell.drivers.docker]
        sandbox_runtime_path = "{Installation.SandboxRuntime}"
        supervisor_image = "{Installation.SupervisorImage}"
        default_image = "{Installation.WorkerImage}"
        image_pull_policy = "never"
        sandbox_pids_limit = {ProcessLimit}
        allow_driver_config = true

        [openshell.supervisor.network]
        additional_ca_bundle = "{authorityFile}"
        """;

    /// <summary>Approves two paths of the mock provider, for curl and OpenCode only.</summary>
    public static string Provider(int port) => $$"""
        id: {{ProviderType}}
        display_name: Mock model
        category: inference
        inference_capable: true
        credentials:
          - name: api_key
            env_vars: [{{CredentialVariable}}]
            required: true
            auth_style: bearer
            header_name: Authorization
        endpoints:
          - host: {{MockProvider.HostName}}
            port: {{port}}
            protocol: rest
            enforcement: enforce
            rules:
              - allow: {method: POST, path: {{MockProvider.ChatPath}}}
              - allow: {method: GET, path: {{MockProvider.EchoPath}}}
        binaries: [/usr/bin/curl, /usr/local/bin/opencode]
        """;

    /// <summary>Lets the worker write to its workspace and /tmp only. No network rule, so everything else is denied.</summary>
    public static string Policy { get; } = $$"""
        version: 1
        filesystem_policy:
          include_workdir: false
          read_only: [/usr, /lib, /etc, /proc, /dev/urandom]
          read_write: [{{Workspace}}, /tmp, /dev/null]
        landlock: {compatibility: hard_requirement}
        process: {run_as_user: '1000', run_as_group: '1000'}
        """;
}
