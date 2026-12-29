using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Tests.Support;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(PostgresFixture))]

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

/// <summary>One PostgreSQL container for all trial tests. Docker must be running.</summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private const string Image = "postgres:18.6";

    private readonly PostgreSqlContainer _server = new PostgreSqlBuilder(Image).Build();

    public async ValueTask InitializeAsync() => await _server.StartAsync();

    /// <summary>Creates an empty database, so that no test sees another one's messages.</summary>
    public async Task<TrialDatabase> CreateDatabaseAsync()
    {
        var name = $"trial_{Guid.NewGuid():N}";
        await using var server = NpgsqlDataSource.Create(_server.GetConnectionString());
        await using var create = server.CreateCommand($"create database {name}");
        await create.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);

        var connection = new NpgsqlConnectionStringBuilder(_server.GetConnectionString()) { Database = name };
        return await TrialDatabase.CreateAsync(connection.ConnectionString);
    }

    public async ValueTask DisposeAsync() => await _server.DisposeAsync();
}
