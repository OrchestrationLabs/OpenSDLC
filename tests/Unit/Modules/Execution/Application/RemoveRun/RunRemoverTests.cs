using OpenSDLC.Modules.Execution.Application.RemoveRun;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.UnitTests.Support.Builders;

namespace OpenSDLC.UnitTests.Modules.Execution.Application.RemoveRun;

public sealed class RunRemoverTests
{
    private readonly InMemoryRunStore _runs = new();
    private readonly RunRemover _remover;

    public RunRemoverTests() => _remover = new RunRemover(_runs);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AFinishedRunIsRemovedOnce()
    {
        var run = RunBuilder.BuildFinished();
        await _runs.AddAsync(run, Token);

        var removed = await _remover.RemoveAsync(run.Id, Token);
        var repeated = await _remover.RemoveAsync(run.Id, Token);

        Assert.Equal(run.Describe(), removed.Value);
        Assert.Equal(RemoveRunRefusal.UnknownRun, repeated.Refusal);
    }

    [Fact]
    public async Task ARunThatWaitsForApprovalIsKept()
    {
        var run = RunBuilder.BuildWithWaitingPlan();
        await _runs.AddAsync(run, Token);

        var refused = await _remover.RemoveAsync(run.Id, Token);

        Assert.Equal(RemoveRunRefusal.NotFinished, refused.Refusal);
        Assert.Same(run, await _runs.UseAsync<Run>(run.Id, found => found, Token));
    }
}
