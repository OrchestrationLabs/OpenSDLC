using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Entities;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Modules.Execution.Domain.Entities;

public sealed class RunTests
{
    private static readonly StageDetails Planning = new(new StageRunId(Guid.NewGuid()), StageName.Planning);

    private static readonly QuestionId Question = new(Guid.NewGuid());

    private readonly Run _run = new(
        new RunId(Guid.NewGuid()), Text("Send one notification"), Planning, new OperationId(Guid.NewGuid()));

    [Fact]
    public void EntriesAreNumberedInOrder()
    {
        Ask();
        _run.Send(Answer(), DateTimeOffset.UnixEpoch);
        _run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);

        Assert.Equal([1, 2, 3], _run.Thread.Select(entry => entry.Header.Sequence));
        Assert.Equal([true, false, true], _run.Thread.Select(entry => entry.Header.IsSimulated));
    }

    [Fact]
    public void ASecondAnswerIsRefused()
    {
        Ask();
        _run.Send(Answer(), DateTimeOffset.UnixEpoch);

        Assert.Equal(SendMessageRefusal.QuestionNotOpen, Refusal(Answer()));
        Assert.Single(_run.Thread.OfType<AnswerEntry>());
    }

    [Fact]
    public void ARepeatedMessageReturnsItsFirstEntry()
    {
        Ask();
        var answer = Answer();

        var first = _run.Send(answer, DateTimeOffset.UnixEpoch);
        var repeated = _run.Send(answer, DateTimeOffset.UnixEpoch.AddDays(1));

        Assert.Same(first.Entry, repeated.Entry);
        Assert.Equal(2, _run.Thread.Count);
    }

    [Fact]
    public void AnotherMessageCannotReuseAnId()
    {
        var note = Note("first");
        _run.Send(note, DateTimeOffset.UnixEpoch);

        Assert.Equal(SendMessageRefusal.IdAlreadyUsed, Refusal(note with { Text = Text("second") }));
    }

    [Fact]
    public void ANoteLeavesTheQuestionOpen()
    {
        Ask();

        _run.Send(Note("approved"), DateTimeOffset.UnixEpoch);

        Assert.Null(Refusal(Answer()));
    }

    [Fact]
    public void AnAnswerAfterTheStageFinishedIsRefused()
    {
        Ask();
        _run.FinishStage(DateTimeOffset.UnixEpoch, isSimulated: true);

        Assert.Equal(SendMessageRefusal.QuestionNotOpen, Refusal(Answer()));
    }

    [Fact]
    public void AMessageForAnotherStageIsRefused()
    {
        Ask();

        Assert.Equal(
            SendMessageRefusal.UnknownStage,
            Refusal(Answer() with { Stage = new StageRunId(Guid.NewGuid()) }));
    }

    [Fact]
    public void AFullStageRefusesNotesButTakesTheAnswer()
    {
        Ask();
        for (var sent = 0; sent < Run.MaxMessages; sent++)
        {
            Assert.Null(Refusal(Note("note")));
        }

        Assert.Equal(SendMessageRefusal.TooManyMessages, Refusal(Note("one too many")));
        Assert.Null(Refusal(Answer()));
    }

    private static HumanText Text(string text) => HumanText.From(text)!;

    private static HumanMessage Answer() => Note("Use PostgreSQL") with { Question = Question };

    private static HumanMessage Note(string text) => new(new MessageId(Guid.NewGuid()), Planning.Id, null, Text(text));

    private void Ask() => _run.Ask(Question, "May I add Redis?", DateTimeOffset.UnixEpoch, isSimulated: true);

    private SendMessageRefusal? Refusal(HumanMessage message) => _run.Send(message, DateTimeOffset.UnixEpoch).Refusal;
}
