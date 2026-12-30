using System.Text.Json;
using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Domain;
using OpenSDLC.Trials.WorkflowRuntime.Orchestration;
using OpenSDLC.Trials.WorkflowRuntime.Workflows;

namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

/// <summary>Reads what is stored, without going through a host. It outlives every host of a test.</summary>
public sealed class TrialDatabase : IAsyncDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(30);

    private readonly NpgsqlDataSource _database;

    private TrialDatabase(string connection)
    {
        Connection = connection;
        _database = NpgsqlDataSource.Create(connection);
    }

    public string Connection { get; }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public static async Task<TrialDatabase> CreateAsync(string connection)
    {
        var database = new TrialDatabase(connection);
        await using var create = database._database.CreateCommand(
            """
            create table workflows (version int primary key, first text not null, columns jsonb not null);
            create table assignments (
                run uuid not null, attempt uuid not null, agent int not null, stage text not null,
                deliveries int not null, primary key (attempt, agent));
            create table remote_work (run uuid not null, attempt uuid not null, agent int not null, stage text not null);
            """);
        await create.ExecuteNonQueryAsync(Token);
        return database;
    }

    /// <summary>Publishes the columns that an operator wrote as JSON.</summary>
    public async Task PublishAsync(int version, string first, string columns)
    {
        var read = JsonSerializer.Deserialize<List<Column>>(columns, JsonSerializerOptions.Web)!;
        var created = Workflow.Create(version, first, read);
        Assert.Null(created.Refusal);
        await new PostgresWorkflowStore(_database).PublishAsync(created.Value!, Token);
    }

    /// <summary>Waits until an agent has taken work of the run.</summary>
    public async Task WaitForAssignmentAsync(Guid run)
    {
        using var patience = CancellationTokenSource.CreateLinkedTokenSource(Token);
        patience.CancelAfter(Patience);

        while ((await AssignmentsAsync(run)).Count == 0)
        {
            await Task.Delay(50, patience.Token);
        }
    }

    /// <summary>Waits until the stored run satisfies the condition, and returns it.</summary>
    public async Task<RunProgress> WaitForAsync(Guid run, Func<RunProgress, bool> condition)
    {
        var started = TimeProvider.System.GetTimestamp();
        RunProgress? progress;

        do
        {
            progress = await ReadAsync(run);

            if (progress is not null && condition(progress))
            {
                return progress;
            }

            await Task.Delay(50, Token);
        }
        while (TimeProvider.System.GetElapsedTime(started) < Patience);

        Assert.Fail($"Waited {Patience} for the run. Last state: {JsonSerializer.Serialize(progress)}");
        return progress!;
    }

    public async Task<RunProgress?> ReadAsync(Guid run)
    {
        // The host creates this table when it starts.
        if (await ScalarAsync<object>("select to_regclass('wolverine.runs')::text") is not string)
        {
            return null;
        }

        await using var select = _database.CreateCommand("select body from wolverine.runs where id = $1");
        select.Parameters.AddWithValue(run);
        return await select.ExecuteScalarAsync(Token) switch
        {
            null => null,
            byte[] bytes => JsonSerializer.Deserialize<RunSaga>(bytes)!.Progress,
            var text => JsonSerializer.Deserialize<RunSaga>((string)text)!.Progress,
        };
    }

    internal async Task<IReadOnlyList<Assignment>> AssignmentsAsync(Guid run)
    {
        await using var select = _database.CreateCommand(
            "select stage, attempt, agent, deliveries from assignments where run = $1 order by stage, agent");
        select.Parameters.AddWithValue(run);
        await using var rows = await select.ExecuteReaderAsync(Token);
        var found = new List<Assignment>();

        while (await rows.ReadAsync(Token))
        {
            found.Add(new Assignment(rows.GetString(0), rows.GetGuid(1), rows.GetInt32(2), rows.GetInt32(3)));
        }

        return found;
    }

    /// <summary>The stage of every piece of work done outside OpenSDLC. Work done twice is listed twice.</summary>
    public async Task<string[]> RemoteWorkAsync(Guid run)
    {
        await using var select = _database.CreateCommand(
            "select coalesce(array_agg(stage order by stage), '{}') from remote_work where run = $1");
        select.Parameters.AddWithValue(run);
        return (string[])(await select.ExecuteScalarAsync(Token))!;
    }

    public Task<long> DeadLettersAsync() => ScalarAsync<long>("select count(*) from wolverine.wolverine_dead_letters");

    public Task ReplayDeadLettersAsync() =>
        ScalarAsync<object>("update wolverine.wolverine_dead_letters set replayable = true");

    public async ValueTask DisposeAsync() => await _database.DisposeAsync();

    private async Task<T> ScalarAsync<T>(string sql)
    {
        await using var command = _database.CreateCommand(sql);
        return (T)(await command.ExecuteScalarAsync(Token))!;
    }
}
