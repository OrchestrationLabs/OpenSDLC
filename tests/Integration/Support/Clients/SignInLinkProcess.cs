using System.Diagnostics;

namespace OpenSDLC.IntegrationTests.Support.Clients;

/// <summary>Runs the sign-in link command as its own process, the way the operator does.</summary>
internal static class SignInLinkProcess
{
    private const string Command = "sign-in-link";

    private const string ApiFile = "OpenSDLC.Api.dll";

    /// <summary>Runs beside the settings file that the API ships with.</summary>
    public static Task<SignInLinkOutput> RunAsync(string secretFile, params string[] options) =>
        RunInAsync(AppContext.BaseDirectory, secretFile, options);

    public static async Task<SignInLinkOutput> RunInAsync(string folder, string secretFile, params string[] options)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = folder,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        string[] arguments =
        [
            Path.Combine(AppContext.BaseDirectory, ApiFile), Command, "--OperatorSecretFile", secretFile, .. options,
        ];
        Array.ForEach(arguments, start.ArgumentList.Add);

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(cancellation);
        var errors = process.StandardError.ReadToEndAsync(cancellation);
        await process.WaitForExitAsync(cancellation);
        return new SignInLinkOutput(process.ExitCode, (await output).Trim(), (await errors).Trim());
    }
}
