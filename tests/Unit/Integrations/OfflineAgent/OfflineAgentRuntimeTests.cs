using OpenSDLC.Integrations.OfflineAgent;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Events;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Integrations.OfflineAgent;

public sealed class OfflineAgentRuntimeTests
{
    private const string Objective = "Send one notification per event";
    private const string Reply = "Use the event id";

    private readonly OfflineAgentRuntime _runtime = new();

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task PlanningProposesAPlanAndWaitsForAnAnswer()
    {
        var question = await AskAsync(NewOperation());

        var events = await ReadAsync(question.Operation, count: 2);

        Assert.Equal([typeof(PlanProposed), typeof(QuestionAsked)], Kinds(events));
        Assert.Equal(1, Assert.IsType<PlanProposed>(events[0]).Revision);
    }

    [Fact]
    public async Task AnsweringTwiceGivesOneRevisedPlanAndNoPatch()
    {
        var question = await AskAsync(NewOperation());

        var first = await _runtime.AnswerAsync(AnswerTo(question), Token);
        var second = await _runtime.AnswerAsync(AnswerTo(question) with { Text = "Something else" }, Token);

        Assert.Equal((AnswerOutcome.Accepted, AnswerOutcome.AlreadyAnswered), (first, second));
        var events = await ReadAllAsync(question.Operation);
        Assert.Equal(
            [typeof(PlanProposed), typeof(QuestionAsked), typeof(PlanProposed), typeof(WorkCompleted)],
            Kinds(events));
        var revised = Assert.IsType<PlanProposed>(events[2]);
        Assert.Equal(2, revised.Revision);
        Assert.Contains(Reply, revised.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task OnlyOneOfManySimultaneousAnswersIsAccepted()
    {
        var question = await AskAsync(NewOperation());

        var outcomes = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => Task.Run(() => _runtime.AnswerAsync(AnswerTo(question), Token), Token)));

        Assert.Single(outcomes, AnswerOutcome.Accepted);
        Assert.Equal(4, (await ReadAllAsync(question.Operation)).Count);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task AnAnswerForAPreviousAttemptLeavesTheQuestionOpen(bool oldOperation, bool oldQuestion)
    {
        var previous = await AskAsync(NewOperation());
        await _runtime.CancelAsync(previous.Operation, Token);
        var current = await AskAsync(NewOperation());

        var stale = await _runtime.AnswerAsync(
            new AgentAnswer(
                oldOperation ? previous.Operation : current.Operation,
                oldQuestion ? previous.Question : current.Question,
                Reply),
            Token);

        Assert.Equal(AnswerOutcome.NoOpenQuestion, stale);
        Assert.Equal(AnswerOutcome.Accepted, await _runtime.AnswerAsync(AnswerTo(current), Token));
    }

    [Fact]
    public async Task TheSameAssignmentGivesTheSameEventsAndPatch()
    {
        var first = await RunBothStagesAsync();
        var second = await RunBothStagesAsync();

        Assert.Equal(Kinds(first), Kinds(second));
        Assert.Equal(Patch(first), Patch(second));
    }

    [Fact]
    public async Task EveryEventIsSimulatedNumberedAndTiedToItsOperation()
    {
        var question = await AskAsync(NewOperation());
        await _runtime.AnswerAsync(AnswerTo(question), Token);

        var events = await ReadAllAsync(question.Operation);

        Assert.All(events, one => Assert.True(one.IsSimulated));
        Assert.All(events, one => Assert.Equal(question.Operation, one.Operation));
        Assert.Equal([1, 2, 3, 4], events.Select(one => one.Sequence));
    }

    [Fact]
    public async Task CancellingBeforeTheAnswerEndsWithoutCompletionOrPatch()
    {
        var question = await AskAsync(NewOperation());

        var cancelled = await _runtime.CancelAsync(question.Operation, Token);
        var late = await _runtime.AnswerAsync(AnswerTo(question), Token);

        Assert.Equal((CancelOutcome.Stopped, AnswerOutcome.NoOpenQuestion), (cancelled, late));
        Assert.Equal(
            [typeof(PlanProposed), typeof(QuestionAsked), typeof(WorkCancelled)],
            Kinds(await ReadAllAsync(question.Operation)));
    }

    [Fact]
    public async Task CancellingFinishedOrUnknownWorkChangesNothing()
    {
        var finished = PatchFor(NewOperation());
        await _runtime.StartAsync(finished, Token);

        Assert.Equal(CancelOutcome.AlreadyEnded, await _runtime.CancelAsync(finished.Operation, Token));
        Assert.Equal(CancelOutcome.UnknownOperation, await _runtime.CancelAsync(NewOperation(), Token));
        Assert.Equal(
            [typeof(PatchProposed), typeof(WorkCompleted)],
            Kinds(await ReadAllAsync(finished.Operation)));
    }

    [Fact]
    public async Task ARepeatedStartKeepsTheOriginalWork()
    {
        var question = await AskAsync(NewOperation());

        var repeated = await AskAsync(question.Operation);

        Assert.Equal(question, repeated);
    }

    [Fact]
    public async Task AnOperationCannotBeReusedForOtherWork()
    {
        var question = await AskAsync(NewOperation());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _runtime.StartAsync(PatchFor(question.Operation), Token));
    }

    [Fact]
    public async Task AReaderThatDisconnectsCanReadEverythingAgain()
    {
        var question = await AskAsync(NewOperation());
        using var connection = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var following = _runtime.ReadEventsAsync(question.Operation, connection.Token).ToListAsync(Token).AsTask();
        await connection.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => following);

        await _runtime.AnswerAsync(AnswerTo(question), Token);

        Assert.Equal(4, (await ReadAllAsync(question.Operation)).Count);
    }

    [Fact]
    public async Task AWaitingReaderReceivesTheEventsThatFollow()
    {
        var question = await AskAsync(NewOperation());
        await using var reader = _runtime.ReadEventsAsync(question.Operation, Token).Skip(2).GetAsyncEnumerator(Token);
        var next = reader.MoveNextAsync().AsTask();
        Assert.False(next.IsCompleted);

        await _runtime.AnswerAsync(AnswerTo(question), Token);

        Assert.True(await next);
        Assert.IsType<PlanProposed>(reader.Current);
    }

    [Fact]
    public async Task ACancelledRequestChangesNothing()
    {
        var question = await AskAsync(NewOperation());
        var unstarted = PatchFor(NewOperation());
        var cancelled = new CancellationToken(canceled: true);

        await Assert.ThrowsAsync<OperationCanceledException>(() => _runtime.StartAsync(unstarted, cancelled));
        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _runtime.AnswerAsync(AnswerTo(question), cancelled));
        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _runtime.CancelAsync(question.Operation, cancelled));

        Assert.Equal(CancelOutcome.UnknownOperation, await _runtime.CancelAsync(unstarted.Operation, Token));
        Assert.Equal(AnswerOutcome.Accepted, await _runtime.AnswerAsync(AnswerTo(question), Token));
    }

    [Fact]
    public async Task AReaderThatIsCancelledGetsNoMoreStoredEvents()
    {
        var finished = PatchFor(NewOperation());
        await _runtime.StartAsync(finished, Token);
        using var connection = new CancellationTokenSource();
        await using var reader = _runtime
            .ReadEventsAsync(finished.Operation, connection.Token).GetAsyncEnumerator(Token);
        Assert.True(await reader.MoveNextAsync());

        await connection.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(() => reader.MoveNextAsync().AsTask());
    }

    private static OperationId NewOperation() => new(Guid.NewGuid());

    private static AgentAnswer AnswerTo(QuestionAsked question) => new(question.Operation, question.Question, Reply);

    private static PatchAssignment PatchFor(OperationId operation) =>
        new(operation, Objective, new ApprovedPlan(Revision: 2, "The approved plan"));

    private static IEnumerable<Type> Kinds(IEnumerable<AgentEvent> events) => events.Select(one => one.GetType());

    private static string Patch(IEnumerable<AgentEvent> events) => events.OfType<PatchProposed>().Single().Patch;

    private async Task<QuestionAsked> AskAsync(OperationId operation)
    {
        await _runtime.StartAsync(new PlanAssignment(operation, Objective), Token);
        return Assert.IsType<QuestionAsked>((await ReadAsync(operation, count: 2))[1]);
    }

    private async Task<IReadOnlyList<AgentEvent>> RunBothStagesAsync()
    {
        var question = await AskAsync(NewOperation());
        await _runtime.AnswerAsync(AnswerTo(question), Token);
        var planning = await ReadAllAsync(question.Operation);
        var approved = planning.OfType<PlanProposed>().Last();

        var patch = new PatchAssignment(NewOperation(), Objective, new ApprovedPlan(approved.Revision, approved.Text));
        await _runtime.StartAsync(patch, Token);

        return [.. planning, .. await ReadAllAsync(patch.Operation)];
    }

    private async Task<IReadOnlyList<AgentEvent>> ReadAsync(OperationId operation, int count) =>
        await _runtime.ReadEventsAsync(operation, Token).Take(count).ToListAsync(Token);

    private async Task<IReadOnlyList<AgentEvent>> ReadAllAsync(OperationId operation) =>
        await _runtime.ReadEventsAsync(operation, Token).ToListAsync(Token);
}
