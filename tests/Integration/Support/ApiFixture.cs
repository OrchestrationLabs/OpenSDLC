using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.IntegrationTests.Support;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(ApiFixture))]

namespace OpenSDLC.IntegrationTests.Support;

/// <summary>
/// One PostgreSQL container for the whole run. Each host it starts is the real
/// <c>Program</c> in memory, pointed at that database. Docker must be running.
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private const string PostgresImage = "postgres:18.6";

    private const string ConnectionSetting = "ConnectionStrings:opensdlc";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder(PostgresImage).Build();

    private readonly List<WebApplicationFactory<Program>> _hosts = [];

    public async ValueTask InitializeAsync() => await _database.StartAsync();

    /// <summary>Starts another host on the same database, as a restart of the API would.</summary>
    public HttpClient StartApi()
    {
        var host = new WebApplicationFactory<Program>().WithWebHostBuilder(
            builder => builder.UseSetting(ConnectionSetting, _database.GetConnectionString()));
        _hosts.Add(host);

        return host.CreateClient();
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var host in _hosts)
        {
            await host.DisposeAsync();
        }

        await _database.DisposeAsync();
    }
}
