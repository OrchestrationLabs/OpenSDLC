using System.Net;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenSDLC.Api.Projects;
using OpenSDLC.Api.Runs;
using OpenSDLC.Api.Sessions;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.Modules.Execution.Contracts;

namespace OpenSDLC.IntegrationTests.Api;

/// <summary>The developer error page would show the session cookie and the CSRF token of the request.</summary>
public sealed class ErrorResponsesTests(ApiFixture api)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(SessionEndpoints.Path, "{\"secret\":[]}")]
    [InlineData(ProjectEndpoints.Path, "{\"name\":5}")]
    [InlineData(RunEndpoints.Path, "{broken")]
    public async Task AMalformedRequestGetsAnEmptyAnswerInDevelopment(string path, string json)
    {
        await using var host = api.StartApi().WithWebHostBuilder(builder => builder.UseEnvironment(Environments.Development));
        using var client = await host.CreateSignedInClientAsync();
        using var body = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await client.PostAsync(RunApi.Relative(path), body, Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(Token));
    }

    [Fact]
    public async Task AFailureInTheApiGetsAnEmptyAnswerInDevelopment()
    {
        await using var host = api
            .StartApi(services => services.AddScoped<IExecutionApi>(_ => throw new InvalidOperationException("Broken on purpose.")))
            .WithWebHostBuilder(builder => builder.UseEnvironment(Environments.Development));
        using var client = await host.CreateSignedInClientAsync();

        using var response = await client.GetAsync(RunApi.Relative($"{RunEndpoints.Path}/{Guid.NewGuid()}"), Token);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(Token));
    }
}
