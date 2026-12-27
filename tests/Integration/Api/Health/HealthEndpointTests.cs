using System.Net;
using System.Net.Mime;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.Api.Health;

namespace OpenSDLC.IntegrationTests.Api.Health;

public sealed class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task HealthAnswersOkWithTheHealthyStatusAsJson()
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri(HealthEndpoint.Path, UriKind.Relative), cancellation);
        var body = await response.Content.ReadAsStringAsync(cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.Json, response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("""{"status":"healthy"}""", body);
    }
}
