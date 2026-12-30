using System.Text.Json;
using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Domain;

namespace OpenSDLC.Trials.WorkflowRuntime.Orchestration;

/// <summary>Reads the last saved state of a run without taking part in its saga.</summary>
public sealed class RunReader(NpgsqlDataSource database)
{
    /// <summary>Returns null when no run has this id.</summary>
    public async Task<RunProgress?> FindAsync(Guid run, CancellationToken cancellation)
    {
        await using var select = database.CreateCommand("select body from wolverine.runs where id = $1");
        select.Parameters.AddWithValue(run);
        return await select.ExecuteScalarAsync(cancellation) switch
        {
            null => null,
            byte[] bytes => JsonSerializer.Deserialize<RunSaga>(bytes)!.Progress,
            var text => JsonSerializer.Deserialize<RunSaga>((string)text)!.Progress,
        };
    }
}
