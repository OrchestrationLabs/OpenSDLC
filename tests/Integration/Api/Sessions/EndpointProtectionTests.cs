using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Sessions;

/// <summary>Reads every mapped endpoint from the host, so a new one is checked without a new test.</summary>
public sealed partial class EndpointProtectionTests(ApiFixture api)
{
    private static readonly string[] OpenEndpoints = ["GET /health", "POST /session", "POST /session/link"];

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task OnlyHealthSignInAndItsLinkAreOpen()
    {
        await using var host = api.StartApi();
        using var anonymous = host.CreatePageClient();
        var endpoints = Endpoints(host);

        Assert.Equal(OpenEndpoints, endpoints.Where(IsOpen).Select(NameOf).Order(StringComparer.Ordinal));
        foreach (var endpoint in endpoints.Where(one => !IsOpen(one)))
        {
            using var response = await SendAsync(anonymous, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{NameOf(endpoint)}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task EveryWriteOfASessionNeedsTheToken()
    {
        await using var host = api.StartApi();
        using var client = await host.CreateSignedInClientAsync();
        client.DefaultRequestHeaders.Remove(OperatorClients.CsrfHeader);
        var writes = Endpoints(host).Where(one => !IsOpen(one) && MethodOf(one) != HttpMethod.Get.Method).ToList();

        Assert.NotEmpty(writes);
        foreach (var write in writes)
        {
            using var response = await SendAsync(client, write);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{NameOf(write)}: {response.StatusCode}");
        }
    }

    /// <summary>No endpoint has this address, so nothing but the default can refuse the request.</summary>
    [Fact]
    public async Task ARequestIsRefusedByDefault()
    {
        await using var host = api.StartApi();
        using var anonymous = host.CreatePageClient();

        using var response = await anonymous.GetAsync(new Uri("/not-mapped", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static List<RouteEndpoint> Endpoints(WebApplicationFactory<Program> host) =>
        [.. host.Services.GetRequiredService<EndpointDataSource>().Endpoints.Cast<RouteEndpoint>()];

    private static bool IsOpen(Endpoint endpoint) => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null;

    private static string NameOf(RouteEndpoint endpoint) => $"{MethodOf(endpoint)} {endpoint.RoutePattern.RawText}";

    private static string MethodOf(Endpoint endpoint) =>
        Assert.Single(endpoint.Metadata.GetRequiredMetadata<IHttpMethodMetadata>().HttpMethods);

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, RouteEndpoint endpoint)
    {
        var path = RouteParameter().Replace(endpoint.RoutePattern.RawText!, $"{Guid.Empty}");
        using var request = new HttpRequestMessage(new HttpMethod(MethodOf(endpoint)), RunApi.Relative(path));
        request.Content = MethodOf(endpoint) == HttpMethod.Post.Method ? JsonContent.Create(new object()) : null;

        return await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, Token);
    }

    [GeneratedRegex(@"\{[^}]+\}")]
    private static partial Regex RouteParameter();
}
