using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.Api.Sessions.Requests;
using OpenSDLC.Api.Sessions.Responses;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Support.Clients;

/// <summary>Creates clients that send what a browser sends from the UI. The contract values are written out.</summary>
internal static class OperatorClients
{
    public const string OwnOrigin = "http://localhost";

    public const string OriginHeader = "Origin";

    public const string CsrfHeader = "X-CSRF-Token";

    public static readonly Uri Session = new("/session", UriKind.Relative);

    public static readonly Uri SignInLink = new("/session/link", UriKind.Relative);

    /// <summary>A page of the UI before the operator signs in.</summary>
    public static HttpClient CreatePageClient(this WebApplicationFactory<Program> host)
    {
        var client = host.CreateClient();
        client.DefaultRequestHeaders.Add(OriginHeader, OwnOrigin);
        return client;
    }

    public static async Task<HttpClient> CreateSignedInClientAsync(this WebApplicationFactory<Program> host)
    {
        var client = host.CreatePageClient();
        using var response = await client.SignInAsync();
        await client.UseTokenOfAsync(response);
        return client;
    }

    public static Task<HttpResponseMessage> SignInAsync(this HttpClient client, string? secret = ApiFixture.Secret) =>
        client.PostAsJsonAsync(Session, new SignInRequest(secret, Code: null), TestContext.Current.CancellationToken);

    public static Task<HttpResponseMessage> SignInWithCodeAsync(this HttpClient client, string code) =>
        client.PostAsJsonAsync(Session, new SignInRequest(Secret: null, code), TestContext.Current.CancellationToken);

    public static Task<HttpResponseMessage> AskForLinkAsync(this HttpClient client, string? secret = ApiFixture.Secret) =>
        client.PostAsJsonAsync(SignInLink, new SignInLinkRequest(secret), TestContext.Current.CancellationToken);

    /// <summary>Returns the code of a fresh one-time link.</summary>
    public static async Task<string> CreateCodeAsync(this HttpClient client)
    {
        using var response = await client.AskForLinkAsync();
        var link = await response.EnsureSuccessStatusCode().Content
            .ReadFromJsonAsync<SignInLinkResponse>(TestContext.Current.CancellationToken);
        return link!.Code;
    }

    /// <summary>Sends the CSRF token of this sign-in with every later request, and returns it.</summary>
    public static async Task<string> UseTokenOfAsync(this HttpClient client, HttpResponseMessage signedIn)
    {
        var session = await signedIn.EnsureSuccessStatusCode().Content
            .ReadFromJsonAsync<SessionResponse>(TestContext.Current.CancellationToken);
        client.DefaultRequestHeaders.Remove(CsrfHeader);
        client.DefaultRequestHeaders.Add(CsrfHeader, session!.CsrfToken);
        return session.CsrfToken;
    }
}
