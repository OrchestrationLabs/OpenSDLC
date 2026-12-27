using System.Net;
using System.Net.Http.Json;
using OpenSDLC.Api.Projects;
using OpenSDLC.IntegrationTests.Support;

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
        using var first = api.StartApi();
        using var added = await first.PostAsJsonAsync(Projects, new AddProjectRequest(" Billing "), cancellation);
        var project = await added.Content.ReadFromJsonAsync<ProjectResponse>(cancellation);

        using var restarted = api.StartApi();
        var found = await restarted.GetFromJsonAsync<ProjectResponse>(added.Headers.Location, cancellation);

        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal(new Uri($"{ContractPath}/{project!.Id}", UriKind.Relative), added.Headers.Location);
        Assert.Equal(new ProjectResponse(project.Id, "Billing"), found);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(LongestName + 1)]
    public async Task ANameThatIsNotAllowedIsRefused(object? name)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var text = name is int length ? new string('n', length) : (string?)name;
        using var client = api.StartApi();

        using var response = await client.PostAsJsonAsync(Projects, new AddProjectRequest(text), cancellation);
        var body = await response.Content.ReadAsStringAsync(cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("\"name\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheLongestNameIsStored()
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var client = api.StartApi();

        using var response = await client.PostAsJsonAsync(
            Projects, new AddProjectRequest(new string('n', LongestName)), cancellation);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task AnUnknownProjectIsNotFound()
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var client = api.StartApi();

        using var response = await client.GetAsync(new Uri($"{ContractPath}/{Guid.Empty}", UriKind.Relative), cancellation);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
