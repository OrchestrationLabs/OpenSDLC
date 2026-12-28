using System.Net;
using OpenSDLC.Api.Health;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api;

/// <summary>The API answers only for loopback host names, so another site's name cannot reach it.</summary>
public sealed class AllowedHostsTests(ApiFixture api)
{
    [Theory]
    [InlineData("localhost", HttpStatusCode.OK)]
    [InlineData("localhost:5000", HttpStatusCode.OK)]
    [InlineData("127.0.0.1:5000", HttpStatusCode.OK)]
    [InlineData("[::1]:5000", HttpStatusCode.OK)]
    [InlineData("attacker.example", HttpStatusCode.BadRequest)]
    [InlineData("localhost.attacker.example:5000", HttpStatusCode.BadRequest)]
    public async Task ARequestIsAnsweredOnlyForALoopbackHostName(string host, HttpStatusCode expected)
    {
        var cancellation = TestContext.Current.CancellationToken;
        await using var server = api.StartApi();
        using var client = server.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(HealthEndpoint.Path, UriKind.Relative));
        request.Headers.Host = host;

        using var response = await client.SendAsync(request, cancellation);

        Assert.Equal(expected, response.StatusCode);
    }
}
