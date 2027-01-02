namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>
/// Prints a one-time sign-in link instead of starting the API. It reads the same settings as the API,
/// so it finds the same secret file and address.
/// </summary>
internal static class SignInLinkCommand
{
    /// <summary>The first argument that selects this command. The sign-in page shows it.</summary>
    public const string Name = "sign-in-link";

    /// <summary>The setting with the address of the API when <c>--urls</c> names none.</summary>
    private const string ApiAddressSetting = "ApiAddress";

    private const string PageAddressSetting = "PageAddress";

    /// <summary>What the UI looks for after the address. A browser sends nothing after the # to a server.</summary>
    private const string CodeFragment = "/#sign-in-code=";

    /// <summary>Returns the exit code.</summary>
    public static async Task<int> RunAsync(IConfiguration settings)
    {
        var secretFile = SessionSetup.SecretFileIn(settings);
        if (!File.Exists(secretFile))
        {
            return Fail(SignInLinkProblems.NoSecretFile(secretFile));
        }

        var apiAddress = settings[WebHostDefaults.ServerUrlsKey]?.Split(';')[0] ?? settings[ApiAddressSetting];
        if (LocalAddress(apiAddress) is not { } api)
        {
            return Fail(SignInLinkProblems.NoLocalAddress("API", apiAddress, WebHostDefaults.ServerUrlsKey));
        }

        var pageAddress = settings[PageAddressSetting];
        if (LocalAddress(pageAddress) is not { } page)
        {
            return Fail(SignInLinkProblems.NoLocalAddress("UI", pageAddress, PageAddressSetting));
        }

        return await PrintLinkAsync(api, page, secretFile);
    }

    /// <summary>Returns null for anything but a web address on this computer.</summary>
    private static Uri? LocalAddress(string? address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var parsed)
        && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps)
        && parsed.IsLoopback
            ? parsed
            : null;

    private static async Task<int> PrintLinkAsync(Uri api, Uri page, string secretFile)
    {
        string secret;

        try
        {
            secret = OperatorSecret.Read(secretFile);
        }
        catch (Exception error) when (error is InvalidOperationException or UnauthorizedAccessException)
        {
            return Fail(error.Message);
        }

        var code = await SignInLinkClient.AskForCodeAsync(api, secret);
        if (code.Refusal is { } refusal)
        {
            return Fail(SignInLinkProblems.NoCode(refusal, api, secretFile));
        }

        Console.WriteLine($"{page.GetLeftPart(UriPartial.Path).TrimEnd('/')}{CodeFragment}{code.Value}");
        return 0;
    }

    private static int Fail(string problem)
    {
        Console.Error.WriteLine(problem);
        return 1;
    }
}
