using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.RemoveRun;

/// <summary>Removes a finished run with its conversation, which makes room for a new one.</summary>
internal sealed class RunRemover(IRunStore runs)
{
    public async Task<Result<RunDetails, RemoveRunRefusal>> RemoveAsync(RunId id, CancellationToken cancellation) =>
        await runs.RemoveAsync(id, Decide, cancellation) ?? RemoveRunRefusal.UnknownRun;

    private static Result<RunDetails, RemoveRunRefusal> Decide(Run run) =>
        run.IsFinished ? run.Describe() : RemoveRunRefusal.NotFinished;
}
