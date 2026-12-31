using System.Net;
using System.Text.Json;
using Microsoft.Net.Http.Headers;
using OpenSDLC.Api.Sessions.Requests;
using OpenSDLC.Api.Sessions.Responses;

namespace OpenSDLC.Api.Sessions;

/// <summary>
/// Prints a one-time sign-in link instead of starting the API. It reads the same settings as the API,
/// so it finds the same secret file and address.
/// </summary>
internal static class SignInLinkCommand
{
    /// <summary>The first argument that selects this command. The sign-in page shows it.</summary>
    public const string Name = "sign-in-link";

    /// <summary>The setting that names another address of the UI.</summary>
    private const string PageAddressSetting = "PageAddress";

    private const string DefaultPageAddress = "http://localhost:5173";

    /// <summary>Where ASP.NET Core listens when no setting names an address.</summary>
    private const string DefaultApiAddress = "http://localhost:5000";

    /// <summary>What the UI looks for after the address. A browser sends nothing after the # to a server.</summary>
    private const string CodeFragment = "/#sign-in-code=";

    /// <summary>Returns the exit code.</summary>
    public static async Task<int> RunAsync(IConfiguration settings)
    {
        var secretFile = SessionSetup.SecretFileIn(settings);
        if (!File.Exists(secretFile))
        {
            return Fail($"There is no secret file at {secretFile}. Start the API once, because it creates the file.");
        }

        var address = settings[WebHostDefaults.ServerUrlsKey]?.Split(';')[0] ?? DefaultApiAddress;
        if (LocalAddress(address) is not { } api)
        {
            return Fail($"{address} is no address on this computer. Name the API with --urls {DefaultApiAddress}");
        }

        var pageAddress = settings[PageAddressSetting] ?? DefaultPageAddress;
        if (LocalAddress(pageAddress) is not { } page)
        {
            return Fail($"{pageAddress} is no address on this computer. Name the UI with --{PageAddressSetting} {DefaultPageAddress}");
        }

        return await PrintLinkAsync(api, page, secretFile);
    }

    /// <summary>Returns null for anything but a web address on this computer.</summary>
    private static Uri? LocalAddress(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var parsed)
        && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps)
        && parsed.IsLoopback
            ? parsed
            : null;

    private static async Task<int> PrintLinkAsync(Uri api, Uri page, string secretFile)
    {
        try
        {
            using var response = await AskForCodeAsync(api, OperatorSecret.Read(secretFile));
            if (!response.IsSuccessStatusCode)
            {
                return Fail(Explain(response.StatusCode, api, secretFile));
            }

            var link = await response.Content.ReadFromJsonAsync<SignInLinkResponse>();
            if (link is not { Code.Length: > 0 })
            {
                return Fail($"The program at {api} sent no code. Check that it is the API of OpenSDLC.");
            }

            Console.WriteLine($"{page.GetLeftPart(UriPartial.Path).TrimEnd('/')}{CodeFragment}{link.Code}");
            return 0;
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException or JsonException)
        {
            return Fail($"The API does not answer at {api}. Start it, then run this command again.");
        }
        catch (Exception error) when (error is InvalidOperationException or UnauthorizedAccessException)
        {
            return Fail(error.Message);
        }
    }

    /// <summary>Sends the secret to this address only, never through a proxy or after a redirect.</summary>
    private static async Task<HttpResponseMessage> AskForCodeAsync(Uri api, string secret)
    {
        using var client = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false });
        client.DefaultRequestHeaders.Add(HeaderNames.Origin, api.GetLeftPart(UriPartial.Authority));
        return await client.PostAsJsonAsync(new Uri(api, SessionEndpoints.LinkPath), new SignInLinkRequest(secret));
    }

    private static string Explain(HttpStatusCode status, Uri api, string secretFile) => status switch
    {
        HttpStatusCode.TooManyRequests => "Too many sign-in attempts. Wait a minute, then try again.",
        HttpStatusCode.Forbidden => $"The API at {api} does not accept the secret in {secretFile}. Restart the API if the file is new.",
        _ => $"The program at {api} answered with status {(int)status}. Check that it is the API of OpenSDLC.",
    };

    private static int Fail(string problem)
    {
        Console.Error.WriteLine(problem);
        return 1;
    }
}
