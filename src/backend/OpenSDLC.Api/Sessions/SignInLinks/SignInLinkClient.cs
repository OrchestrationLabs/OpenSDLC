using System.Net;
using System.Text.Json;
using Microsoft.Net.Http.Headers;
using OpenSDLC.Api.Sessions.Requests;
using OpenSDLC.Api.Sessions.Responses;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>Asks the running API for the code of a sign-in link.</summary>
internal static class SignInLinkClient
{
    public static async Task<Result<string, SignInLinkRefusal>> AskForCodeAsync(Uri api, string secret)
    {
        try
        {
            using var response = await SendAsync(api, secret);

            return response.StatusCode switch
            {
                HttpStatusCode.OK => await ReadCodeAsync(response),
                HttpStatusCode.Forbidden => SignInLinkRefusal.WrongSecret,
                HttpStatusCode.TooManyRequests => SignInLinkRefusal.TooManyAttempts,
                _ => SignInLinkRefusal.NotTheApi,
            };
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            return SignInLinkRefusal.NoAnswer;
        }
        catch (JsonException)
        {
            return SignInLinkRefusal.NotTheApi;
        }
    }

    /// <summary>Sends the secret to this address only, never through a proxy or after a redirect.</summary>
    private static async Task<HttpResponseMessage> SendAsync(Uri api, string secret)
    {
        using var client = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false });
        client.DefaultRequestHeaders.Add(HeaderNames.Origin, api.GetLeftPart(UriPartial.Authority));
        return await client.PostAsJsonAsync(new Uri(api, SessionEndpoints.LinkPath), new SignInLinkRequest(secret));
    }

    private static async Task<Result<string, SignInLinkRefusal>> ReadCodeAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<SignInLinkResponse>() is { Code: { Length: > 0 } code }
            ? code
            : SignInLinkRefusal.NotTheApi;
}
