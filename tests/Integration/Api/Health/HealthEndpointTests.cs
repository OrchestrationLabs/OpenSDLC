using System.Net;
using System.Net.Mime;
using System.Text.Json.Nodes;
using OpenSDLC.Api.Health;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Health;

/// <summary>
/// Guards the contract shared with the UI. The contract values are written out here
/// instead of read from the production constants, so that changing a constant fails a test.
/// </summary>
public sealed class HealthEndpointTests(ApiFixture api)
{
    private const string ContractPath = "/health";

    private const string ContractBody = """{"status":"healthy"}""";

    [Fact]
    public void ThePathIsTheOneTheUiCalls() => Assert.Equal(ContractPath, HealthEndpoint.Path);

    [Fact]
    public async Task HealthAnswersOkWithTheHealthyStatusAsJson()
    {
        var cancellation = TestContext.Current.CancellationToken;
        await using var host = api.StartApi();
        using var client = host.CreateClient();

        using var response = await client.GetAsync(new Uri(HealthEndpoint.Path, UriKind.Relative), cancellation);
        var body = await response.Content.ReadAsStringAsync(cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.Json, response.Content.Headers.ContentType?.MediaType);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(ContractBody), JsonNode.Parse(body)), body);
    }
}
