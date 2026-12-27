using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.IntegrationTests.Support;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(ApiFixture))]

namespace OpenSDLC.IntegrationTests.Support;

/// <summary>
/// One PostgreSQL container for the whole run. Docker must be running.
/// The fixture keeps no list of hosts, so tests may use it at the same time.
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private const string PostgresImage = "postgres:18.6";

    private const string ConnectionSetting = "ConnectionStrings:opensdlc";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder(PostgresImage).Build();

    public async ValueTask InitializeAsync() => await _database.StartAsync();

    /// <summary>Starts the real <c>Program</c> in memory on the shared database. Disposing it stops that host.</summary>
    public WebApplicationFactory<Program> StartApi() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(
            builder => builder.UseSetting(ConnectionSetting, _database.GetConnectionString()));

    public async ValueTask DisposeAsync() => await _database.DisposeAsync();
}
