namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>Prints a one-time sign-in link instead of starting the API.</summary>
internal static class SignInLinkCommand
{
    /// <summary>The first argument that selects this command. The sign-in page shows it.</summary>
    public const string Name = "sign-in-link";

    /// <summary>What the UI looks for after the address. A browser sends nothing after the # to a server.</summary>
    private const string CodeFragment = "/#sign-in-code=";

    /// <summary>Returns the exit code.</summary>
    public static async Task<int> RunAsync(SignInLinkOptions options, OperatorSecretOptions secret)
    {
        var addresses = new SignInLinkOptionsValidator().Validate(name: null, options);
        if (addresses.Failed)
        {
            return Fail(addresses.FailureMessage);
        }

        if (!File.Exists(secret.OperatorSecretFile))
        {
            return Fail(SignInLinkProblems.NoSecretFile(secret.OperatorSecretFile));
        }

        return await PrintLinkAsync(new Uri(options.CalledAddress!), new Uri(options.PageAddress!), secret.OperatorSecretFile);
    }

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
