using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>The work that agents did outside OpenSDLC. Its table accepts the same work twice, as a real system may.</summary>
public sealed class RemoteWork(NpgsqlDataSource database)
{
    /// <summary>
    /// Looks the work up by attempt and agent, and does it only when it is not there. Deliveries of the same
    /// assignment take turns, each on one connection. The lock ends with the transaction, also when the process dies.
    /// </summary>
    public async Task DoOnceAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await using var connection = await database.OpenConnectionAsync(cancellation);
        await using var turn = await connection.BeginTransactionAsync(cancellation);
        await using var wait = new NpgsqlCommand("select pg_advisory_xact_lock(hashtextextended($1, 0))", connection, turn);
        wait.Parameters.AddWithValue($"{assignment.Attempt}/{assignment.Agent}");
        await wait.ExecuteNonQueryAsync(cancellation);

        await using var find = new NpgsqlCommand(
            "select exists (select from remote_work where attempt = $1 and agent = $2)", connection, turn);
        find.Parameters.AddWithValue(assignment.Attempt);
        find.Parameters.AddWithValue(assignment.Agent);

        if (await find.ExecuteScalarAsync(cancellation) is true)
        {
            return;
        }

        await using var work = new NpgsqlCommand(
            "insert into remote_work (run, attempt, agent, stage) values ($1, $2, $3, $4)", connection, turn);
        work.Parameters.AddWithValue(assignment.RunId);
        work.Parameters.AddWithValue(assignment.Attempt);
        work.Parameters.AddWithValue(assignment.Agent);
        work.Parameters.AddWithValue(assignment.Column);
        await work.ExecuteNonQueryAsync(cancellation);
        await turn.CommitAsync(cancellation);
    }
}
