using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>
/// How often a fake agent received each assignment. It is written outside the saga's transaction, so a kill keeps it.
/// </summary>
public sealed class AgentLedger(NpgsqlDataSource database)
{
    public async Task RecordAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await using var upsert = database.CreateCommand(
            """
            insert into assignments (run, attempt, agent, stage, deliveries) values ($1, $2, $3, $4, 1)
            on conflict (attempt, agent) do update set deliveries = assignments.deliveries + 1
            """);
        upsert.Parameters.AddWithValue(assignment.RunId);
        upsert.Parameters.AddWithValue(assignment.Attempt);
        upsert.Parameters.AddWithValue(assignment.Agent);
        upsert.Parameters.AddWithValue(assignment.Column);
        await upsert.ExecuteNonQueryAsync(cancellation);
    }
}
