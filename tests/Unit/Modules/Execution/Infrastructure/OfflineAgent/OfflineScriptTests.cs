using System.Diagnostics;
using OpenSDLC.Modules.Execution.Infrastructure.OfflineAgent;

namespace OpenSDLC.UnitTests.Modules.Execution.Infrastructure.OfflineAgent;

public sealed class OfflineScriptTests
{
    private const string FaultyNotifier =
        "const sent = [];\n\nexport function deliver(event) {\n  sent.push(event.id);\n}\n";

    private const string FixedNotifier =
        "const sent = [];\n\nexport function deliver(event) {\n"
        + "  if (sent.includes(event.id)) {\n    return;\n  }\n\n  sent.push(event.id);\n}\n";

    [Fact]
    public async Task ThePatchAppliesToAFreshCopyOfTheFaultyFile()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var folder = Directory.CreateTempSubdirectory("opensdlc-patch-");

        try
        {
            var notifier = Path.Combine(folder.FullName, "notifier.js");
            await File.WriteAllTextAsync(notifier, FaultyNotifier, cancellation);

            Assert.Equal(0, await ApplyAsync(OfflineScript.Patch, folder.FullName, cancellation));

            Assert.Equal(FixedNotifier, await File.ReadAllTextAsync(notifier, cancellation));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    private static async Task<int> ApplyAsync(string patch, string folder, CancellationToken cancellation)
    {
        var start = new ProcessStartInfo("git", ["-c", "core.autocrlf=false", "apply", "-"])
        {
            WorkingDirectory = folder,
            RedirectStandardInput = true,
        };
        using var git = Process.Start(start)!;
        await git.StandardInput.WriteAsync(patch.AsMemory(), cancellation);
        git.StandardInput.Close();
        await git.WaitForExitAsync(cancellation);

        return git.ExitCode;
    }
}
