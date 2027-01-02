using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

/// <summary>The pinned OpenShell package and container images. Nothing is installed on the host.</summary>
public sealed class Installation : IAsyncLifetime
{
    public const string Version = "0.1.15";
    public const string PackageUrl = $"https://github.com/ai-openshell/packages/releases/download/v{Version}/openshell_amd64.deb";
    public const string PackageSha256 = "fbb4cdb058e35a6026fd0277ced6c82fa48e805f949cf7ca3d305f2131341a90";
    public const string SupervisorImage = "quay.io/ai-openshell/supervisor@sha256:98c60b037187a12fbe8cb5a19cf005f5891e82d911b717c865fa50d01dd98460";
    public const string WorkerImage = "opensdlc-workspace-isolation-trial";

    /// <summary>The program of the gateway.</summary>
    public const string GatewayProgram = "openshelld";

    /// <summary>What OpenShell itself runs in every sandbox.</summary>
    public const string SandboxProgram = "openshell-sandbox";

    private static readonly string TrialFolder = typeof(Installation).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(one => one.Key == "TrialFolder").Value!;

    private static readonly string Artifacts = Path.Combine(TrialFolder, "artifacts");
    private static readonly string Unpacked = Path.Combine(Artifacts, $"openshell-{Version}");

    public static string Programs => Path.Combine(Unpacked, "usr", "bin");

    public static string SandboxRuntime => Path.Combine(Unpacked, "usr", "lib", "openshell", SandboxProgram);

    private static bool IsSupported => OperatingSystem.IsLinux() && RuntimeInformation.OSArchitecture == Architecture.X64;

    /// <summary>Skips the calling test on a computer that cannot run the trial.</summary>
    public static void SkipUnlessSupported() =>
        Assert.SkipUnless(IsSupported, "The trial pins the Linux x64 package and reads /proc.");

    /// <summary>Prepares nothing on an unsupported computer. A skip here would count as a failure of every test.</summary>
    public async ValueTask InitializeAsync()
    {
        if (!IsSupported)
        {
            return;
        }

        await UnpackAsync();
        await BuildWorkerImageAsync();

        if (!(await HostCommand.RunAsync("docker", ["image", "inspect", SupervisorImage])).Succeeded)
        {
            (await HostCommand.RunAsync("docker", ["pull", "--quiet", SupervisorImage])).Required();
        }
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>Downloads the package once. Nothing is unpacked unless the checksum matches.</summary>
    private static async Task UnpackAsync()
    {
        if (File.Exists(SandboxRuntime))
        {
            return;
        }

        using var http = new HttpClient();
        var content = await http.GetByteArrayAsync(PackageUrl);
        Assert.Equal(PackageSha256, Convert.ToHexStringLower(SHA256.HashData(content)));
        Directory.CreateDirectory(Artifacts);
        var package = Path.Combine(Artifacts, Path.GetFileName(PackageUrl));
        await File.WriteAllBytesAsync(package, content);
        (await HostCommand.RunAsync("dpkg-deb", ["--extract", package, Unpacked])).Required();
    }

    private static async Task BuildWorkerImageAsync()
    {
        var openCode = Path.Combine(TrialFolder, "..", "AgentRuntime", "node_modules", "opencode-linux-x64", "bin");
        var recipe = Path.Combine(TrialFolder, "Worker", "Dockerfile");
        (await HostCommand.RunAsync("docker", ["build", "--quiet", "--tag", WorkerImage, "--file", recipe, openCode])).Required();
    }
}
