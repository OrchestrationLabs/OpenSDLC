using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.IntegrationTests.Support.Files;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(ApiFixture))]

namespace OpenSDLC.IntegrationTests.Support.Fixtures;

/// <summary>
/// One PostgreSQL container for the whole run. Docker must be running.
/// The fixture keeps no list of hosts, so tests may use it at the same time.
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    /// <summary>The operator's secret in every host that a test starts.</summary>
    public const string Secret = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    public const string SecretFileSetting = "OperatorSecretFile";

    private const string PostgresImage = "postgres:18.6";

    private const string ConnectionSetting = "ConnectionStrings:opensdlc";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder(PostgresImage).Build();

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("opensdlc-tests-");

    private string SecretFile => Path.Combine(_folder.FullName, "operator-secret");

    public async ValueTask InitializeAsync()
    {
        await OwnerFile.WriteAsync(SecretFile, Secret);
        await _database.StartAsync();
    }

    /// <summary>Starts the real <c>Program</c> in memory on the shared database, with any test services added last. Disposing it stops that host.</summary>
    public WebApplicationFactory<Program> StartApi(Action<IServiceCollection>? testServices = null) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseSetting(ConnectionSetting, _database.GetConnectionString())
            .UseSetting(SecretFileSetting, SecretFile)
            .ConfigureTestServices(services => testServices?.Invoke(services)));

    public async ValueTask DisposeAsync()
    {
        _folder.Delete(recursive: true);
        await _database.DisposeAsync();
    }
}
