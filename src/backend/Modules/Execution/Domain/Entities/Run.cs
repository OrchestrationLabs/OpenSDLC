using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Domain.Entities;

/// <summary>One card's work and its conversation. Only one caller at a time may use it.</summary>
internal sealed class Run(RunId id, HumanText objective, StageDetails stage, OperationId operation)
{
    public const int MaxMessages = 200;

    private readonly List<ThreadEntry> _thread = [];
    private readonly Dictionary<MessageId, (HumanMessage Message, ThreadEntry Entry)> _messages = [];
    private QuestionId? _openQuestion;

    public RunId Id { get; } = id;

    public HumanText Objective { get; } = objective;

    public StageDetails Stage { get; } = stage;

    /// <summary>The agent's attempt at the current stage.</summary>
    public OperationId Operation { get; } = operation;

    public IReadOnlyList<ThreadEntry> Thread => _thread;

    public void ProposePlan(int revision, string text, DateTimeOffset time, bool isSimulated) =>
        _thread.Add(new PlanEntry(Next(time, isSimulated), revision, text));

    public void Ask(QuestionId question, string prompt, DateTimeOffset time, bool isSimulated)
    {
        _openQuestion = question;
        _thread.Add(new QuestionEntry(Next(time, isSimulated), question, prompt));
    }

    public void FinishStage(DateTimeOffset time, bool isSimulated)
    {
        _openQuestion = null;
        _thread.Add(new StageFinishedEntry(Next(time, isSimulated)));
    }

    /// <summary>Stores an answer to the open question, or a note. A repeated message returns its first entry.</summary>
    public SendMessageResult Send(HumanMessage message, DateTimeOffset time)
    {
        if (_messages.TryGetValue(message.Id, out var sent))
        {
            return sent.Message == message
                ? SendMessageResult.Stored(sent.Entry)
                : SendMessageResult.Refused(SendMessageRefusal.IdAlreadyUsed);
        }

        if (Refusal(message) is { } refusal)
        {
            return SendMessageResult.Refused(refusal);
        }

        var entry = Entry(message, time);
        _thread.Add(entry);
        _messages.Add(message.Id, (message, entry));

        return SendMessageResult.Stored(entry);
    }

    private SendMessageRefusal? Refusal(HumanMessage message)
    {
        if (message.Stage != Stage.Id)
        {
            return SendMessageRefusal.UnknownStage;
        }

        if (message.Question is { } question)
        {
            return question == _openQuestion ? null : SendMessageRefusal.QuestionNotOpen;
        }

        return _messages.Count < MaxMessages ? null : SendMessageRefusal.TooManyMessages;
    }

    private ThreadEntry Entry(HumanMessage message, DateTimeOffset time)
    {
        if (message.Question is not { } question)
        {
            return new NoteEntry(Next(time, isSimulated: false), message.Text.Value);
        }

        _openQuestion = null;
        return new AnswerEntry(Next(time, isSimulated: false), question, message.Text.Value);
    }

    private EntryHeader Next(DateTimeOffset time, bool isSimulated) => new(_thread.Count + 1, time, Stage, isSimulated);
}
