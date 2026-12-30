using OpenSDLC.Modules.Execution.Application.Ports;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.SharedKernel;
using OpenSDLC.UnitTests.Support.Builders;

namespace OpenSDLC.UnitTests.Modules.Execution.Infrastructure.Memory;

public sealed class InMemoryRunStoreTests
{
    private readonly InMemoryRunStore _store = new();

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AFullStoreRefusesNewRunsAndKeepsTheOldOnes()
    {
        var first = RunBuilder.Build();
        await _store.AddAsync(first, Token);
        for (var added = 1; added < InMemoryRunStore.Capacity; added++)
        {
            Assert.Equal(AddRunOutcome.Added, await _store.AddAsync(RunBuilder.Build(), Token));
        }

        Assert.Equal(AddRunOutcome.Full, await _store.AddAsync(RunBuilder.Build(), Token));
        Assert.Equal(AddRunOutcome.AlreadyThere, await _store.AddAsync(first, Token));
        Assert.Same(first, await _store.UseAsync(first.Id, run => run, Token));
    }

    [Fact]
    public async Task AFollowerMissesNothingWrittenWhileItReads()
    {
        const int count = 500;
        var run = RunBuilder.Build();
        await _store.AddAsync(run, Token);
        var entries = await _store.FollowAsync(run.Id, after: 0, Token);
        var following = Task.Run(() => entries!.Take(count).ToListAsync(Token).AsTask(), Token);

        for (var plan = 1; plan <= count; plan++)
        {
            await ProposeAsync(run.Id, plan);
        }

        Assert.Equal(Enumerable.Range(1, count), (await following).Select(entry => entry.Header.Sequence));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    public async Task AFollowerStartsAfterTheLastEntryItSaw(int after, int expected)
    {
        var run = RunBuilder.Build();
        await _store.AddAsync(run, Token);
        await ProposeAsync(run.Id, 1);
        await ProposeAsync(run.Id, 2);
        var entries = await _store.FollowAsync(run.Id, after, Token);
        var next = entries!.FirstAsync(Token).AsTask();

        await ProposeAsync(run.Id, 3);

        Assert.Equal(expected, (await next).Header.Sequence);
    }

    [Fact]
    public async Task ARemovedRunEndsItsFollowersAfterTheirLastEntry()
    {
        var run = RunBuilder.Build();
        await _store.AddAsync(run, Token);
        await ProposeAsync(run.Id, 1);
        var entries = await _store.FollowAsync(run.Id, after: 0, Token);
        await using var follower = entries!.GetAsyncEnumerator(Token);
        Assert.True(await follower.MoveNextAsync());
        var next = follower.MoveNextAsync().AsTask();

        await _store.RemoveAsync(run.Id, Allow, Token);

        Assert.False(await next.WaitAsync(TimeSpan.FromSeconds(10), Token));
        Assert.Null(await _store.UseAsync(run.Id, found => found, Token));
    }

    /// <summary>A removal that decides on a run already gone could take a newer one with the same id.</summary>
    [Fact]
    public async Task ASecondRemovalAtTheSameMomentFindsNoRunToDecideOn()
    {
        var run = RunBuilder.Build();
        await _store.AddAsync(run, Token);
        var second = Task.FromResult<Result<Run, RemoveRunRefusal>?>(null);
        using var pause = new ManualResetEventSlim();

        var first = await _store.RemoveAsync(run.Id, DecideWhileASecondOneArrives, Token);

        Assert.Same(run, first?.Value);
        Assert.Null(await second);

        Result<Run, RemoveRunRefusal> DecideWhileASecondOneArrives(Run found)
        {
            second = Task.Run(() => _store.RemoveAsync(run.Id, Allow, Token), Token);
            pause.Wait(TimeSpan.FromMilliseconds(200), Token);
            return found;
        }
    }

    [Fact]
    public async Task AnUnknownRunHasNothingToFollow() =>
        Assert.Null(await _store.FollowAsync(new RunId(Guid.NewGuid()), after: 0, Token));

    private static Result<Run, RemoveRunRefusal> Allow(Run run) => run;

    private Task<Run?> ProposeAsync(RunId id, int revision) => _store.UseAsync(
        id,
        run =>
        {
            run.ProposePlan(revision, "plan", DateTimeOffset.UnixEpoch, isSimulated: true);
            return run;
        },
        Token);
}
