using System.Diagnostics;

namespace OpenSDLC.IntegrationTests.Support.Clients;

/// <summary>Runs the sign-in link command as its own process, the way the operator does.</summary>
internal static class SignInLinkProcess
{
    public const string DefaultPageAddress = "http://localhost:5173";

    private const string Command = "sign-in-link";

    public static async Task<SignInLinkOutput> RunAsync(
        string apiAddress, string secretFile, string pageAddress = DefaultPageAddress)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true };
        string[] arguments =
        [
            Path.Combine(AppContext.BaseDirectory, "OpenSDLC.Api.dll"),
            Command, "--urls", apiAddress, "--OperatorSecretFile", secretFile, "--PageAddress", pageAddress,
        ];
        Array.ForEach(arguments, start.ArgumentList.Add);

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(cancellation);
        var errors = process.StandardError.ReadToEndAsync(cancellation);
        await process.WaitForExitAsync(cancellation);
        return new SignInLinkOutput(process.ExitCode, (await output).Trim(), (await errors).Trim());
    }
}
