using System.Text.Json;
using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Domain;

namespace OpenSDLC.Trials.WorkflowRuntime.Workflows;

public sealed class PostgresWorkflowStore(NpgsqlDataSource database) : IWorkflowStore
{
    public async Task PublishAsync(Workflow workflow, CancellationToken cancellation)
    {
        await using var insert = database.CreateCommand(
            "insert into workflows (version, first, columns) values ($1, $2, $3::jsonb)");
        insert.Parameters.AddWithValue(workflow.Version);
        insert.Parameters.AddWithValue(workflow.First.Name);
        insert.Parameters.AddWithValue(JsonSerializer.Serialize(workflow.Columns));
        await insert.ExecuteNonQueryAsync(cancellation);
    }

    public async Task<Workflow> ReadAsync(int version, CancellationToken cancellation)
    {
        await using var select = database.CreateCommand("select first, columns from workflows where version = $1");
        select.Parameters.AddWithValue(version);
        await using var row = await select.ExecuteReaderAsync(cancellation);

        if (!await row.ReadAsync(cancellation))
        {
            throw new InvalidOperationException($"Workflow version {version} was not published.");
        }

        var columns = JsonSerializer.Deserialize<List<Column>>(row.GetString(1))!;
        return Workflow.Create(version, row.GetString(0), columns).Value
            ?? throw new InvalidOperationException($"Workflow version {version} is not valid.");
    }
}
