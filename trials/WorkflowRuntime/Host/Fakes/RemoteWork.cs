using Npgsql;
using OpenSDLC.Trials.WorkflowRuntime.Messages;

namespace OpenSDLC.Trials.WorkflowRuntime.Fakes;

/// <summary>The work that agents did outside OpenSDLC. Its table accepts the same work twice, as a real system may.</summary>
public sealed class RemoteWork(NpgsqlDataSource database)
{
    /// <summary>Looks the work up by attempt and agent, and does it only when it is not there.</summary>
    public async Task DoOnceAsync(StartAssignment assignment, CancellationToken cancellation)
    {
        await using var find = database.CreateCommand(
            "select exists (select from remote_work where attempt = $1 and agent = $2)");
        find.Parameters.AddWithValue(assignment.Attempt);
        find.Parameters.AddWithValue(assignment.Agent);

        if (await find.ExecuteScalarAsync(cancellation) is true)
        {
            return;
        }

        await using var work = database.CreateCommand(
            "insert into remote_work (run, attempt, agent, stage) values ($1, $2, $3, $4)");
        work.Parameters.AddWithValue(assignment.RunId);
        work.Parameters.AddWithValue(assignment.Attempt);
        work.Parameters.AddWithValue(assignment.Agent);
        work.Parameters.AddWithValue(assignment.Column);
        await work.ExecuteNonQueryAsync(cancellation);
    }
}
