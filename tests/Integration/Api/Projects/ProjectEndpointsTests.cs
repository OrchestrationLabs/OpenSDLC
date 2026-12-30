using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.Api.Projects;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Projects;

/// <summary>Runs against PostgreSQL. The contract values are written out, not read from the constants.</summary>
public sealed class ProjectEndpointsTests(ApiFixture api)
{
    private const string ContractPath = "/projects";

    private const int LongestName = 200;

    private static readonly Uri Projects = new(ContractPath, UriKind.Relative);

    [Fact]
    public void ThePathIsTheContractPath() => Assert.Equal(ContractPath, ProjectEndpoints.Path);

    [Fact]
    public async Task AnAddedProjectIsReadBackAfterTheApiRestarts()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var first = api.StartApi();
        using var added = await AddAsync(first, " Billing ", cancellation);
        var project = await added.Content.ReadFromJsonAsync<ProjectResponse>(cancellation);
        await first.DisposeAsync();

        await using var restarted = api.StartApi();
        using var client = await restarted.CreateSignedInClientAsync();
        var found = await client.GetFromJsonAsync<ProjectResponse>(added.Headers.Location, cancellation);

        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal(new ProjectResponse(project!.Id, "Billing"), found);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Bill\0ing")]
    [InlineData(LongestName + 1)]
    public async Task ANameThatIsNotAllowedIsRefused(object? name)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var text = name is int length ? new string('n', length) : (string?)name;
        await using var host = api.StartApi();

        using var response = await AddAsync(host, text, cancellation);
        var body = await response.Content.ReadAsStringAsync(cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("\"name\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheLongestNameIsStored()
    {
        await using var host = api.StartApi();

        using var response = await AddAsync(host, new string('n', LongestName), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData("http://localhost:5000", ContractPath)]
    [InlineData("http://localhost:5000", $"{ContractPath}/")]
    [InlineData("http://localhost:5173/api", ContractPath)]
    [InlineData("http://localhost:5173/api", $"{ContractPath}/")]
    public async Task TheLocationOfAnAddedProjectResolvesWithAndWithoutAProxyPrefix(string address, string path)
    {
        var cancellation = TestContext.Current.CancellationToken;
        await using var host = api.StartApi();
        using var client = await host.CreateSignedInClientAsync();

        using var response = await client.PostAsJsonAsync(
            new Uri(path, UriKind.Relative), new AddProjectRequest("Billing"), cancellation);
        var project = await response.Content.ReadFromJsonAsync<ProjectResponse>(cancellation);

        Assert.Equal(
            new Uri($"{address}{ContractPath}/{project!.Id}"),
            new Uri(new Uri($"{address}{path}"), response.Headers.Location!));
    }

    [Fact]
    public async Task AnUnknownProjectIsNotFound()
    {
        await using var host = api.StartApi();
        using var client = await host.CreateSignedInClientAsync();

        using var response = await client.GetAsync(
            new Uri($"{ContractPath}/{Guid.Empty}", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> AddAsync(
        WebApplicationFactory<Program> host, string? name, CancellationToken cancellation)
    {
        using var client = await host.CreateSignedInClientAsync();

        return await client.PostAsJsonAsync(Projects, new AddProjectRequest(name), cancellation);
    }
}
