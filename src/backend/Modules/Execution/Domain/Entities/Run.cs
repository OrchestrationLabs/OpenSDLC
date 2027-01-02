using System.Diagnostics;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.Rules;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Domain.Entities;

/// <summary>One card's work and its conversation. Only one caller at a time may use it.</summary>
internal sealed class Run(RunId id, HumanText objective, StageDetails stage, OperationId operation)
{
    /// <summary>The most messages one stage holds.</summary>
    public const int MaxMessages = 200;

    private readonly List<ThreadEntry> _thread = [];
    private readonly Dictionary<MessageId, (HumanMessage Message, ThreadEntry Entry)> _messages = [];
    private readonly HashSet<QuestionId> _undelivered = [];
    private readonly HashSet<StageRunId> _leftStages = [];
    private QuestionId? _openQuestion;
    private int _acceptedEvents;

    public RunId Id { get; } = id;

    public HumanText Objective { get; } = objective;

    public StageDetails Stage { get; private set; } = stage;

    /// <summary>The agent's attempt at the current stage.</summary>
    public OperationId Operation { get; private set; } = operation;

    public IReadOnlyList<ThreadEntry> Thread => _thread;

    /// <summary>True when no agent works on the run and no decision waits. Such a run never continues.</summary>
    public bool IsFinished => HasEnded && WaitingPlan() is null;

    private IEnumerable<ThreadEntry> StageThread => _thread.Where(entry => entry.Header.Stage.Id == Stage.Id);

    private bool HasEnded => StageThread.Any(entry => entry is StageFinishedEntry or AgentStoppedEntry);

    public RunDetails Describe() => new(Id, Objective.Value, Stage);

    /// <summary>
    /// Accepts the next event the agent reports. Returns false for one that was accepted before.
    /// Throws for an event of other work, after a gap or after the work ended.
    /// </summary>
    public bool TryAcceptEvent(OperationId operation, int sequence)
    {
        if (operation != Operation || sequence > _acceptedEvents + 1)
        {
            throw new InvalidOperationException(
                $"{Operation} expects event {_acceptedEvents + 1}, not event {sequence} of {operation}.");
        }

        if (sequence <= _acceptedEvents)
        {
            return false;
        }

        if (HasEnded)
        {
            throw new InvalidOperationException($"{Operation} has ended, but reports event {sequence}.");
        }

        _acceptedEvents = sequence;
        return true;
    }

    /// <summary>
    /// Adds the plan exactly as the agent wrote it. A plan over a limit is refused and ends the stage.
    /// Throws unless the revision is positive and higher than the last one of the stage.
    /// </summary>
    public Result<PlanEntry, AgentOutputRefusal> ProposePlan(
        int revision, string text, DateTimeOffset time, bool isSimulated)
    {
        var last = LastPlan()?.Revision ?? 0;

        if (revision <= last)
        {
            throw new InvalidOperationException($"{Operation} proposes revision {revision} after revision {last}.");
        }

        if (RefuseOverLimit(text, AgentOutputLimits.MaxPlanLength, AgentOutputRefusal.PlanTooLong, time) is { } refusal)
        {
            return refusal;
        }

        var plan = new PlanEntry(Next(time, isSimulated), revision, text);
        _thread.Add(plan);
        return plan;
    }

    /// <summary>Opens a question exactly as the agent wrote it. A question over a limit is refused and ends the stage.</summary>
    public Result<QuestionEntry, AgentOutputRefusal> Ask(
        QuestionId question, string prompt, DateTimeOffset time, bool isSimulated)
    {
        if (RefuseOverLimit(prompt, AgentOutputLimits.MaxQuestionLength, AgentOutputRefusal.QuestionTooLong, time) is { } refusal)
        {
            return refusal;
        }

        var asked = new QuestionEntry(Next(time, isSimulated), question, prompt);
        _openQuestion = question;
        _thread.Add(asked);
        return asked;
    }

    /// <summary>Ends the stage. Throws when the agent left out the plan or patch that the stage must produce.</summary>
    public void FinishStage(DateTimeOffset time, bool isSimulated)
    {
        if (!StageThread.Any(IsRequiredOutput))
        {
            throw new InvalidOperationException($"{Operation} completed {Stage.Name} without its result.");
        }

        _openQuestion = null;
        _thread.Add(new StageFinishedEntry(Next(time, isSimulated)));
    }

    /// <summary>Adds the patch exactly as the agent wrote it. A patch over a limit is refused and ends the stage.</summary>
    public Result<PatchEntry, AgentOutputRefusal> ProposePatch(string patch, DateTimeOffset time, bool isSimulated)
    {
        if (RefuseOverLimit(patch, AgentOutputLimits.MaxPatchLength, AgentOutputRefusal.PatchTooLong, time) is { } refusal)
        {
            return refusal;
        }

        var proposed = new PatchEntry(Next(time, isSimulated), patch);
        _thread.Add(proposed);
        return proposed;
    }

    /// <summary>Closes the stage after an error of its agent. Work that already ended changes nothing.</summary>
    public void StopAgent(OperationId operation, DateTimeOffset time)
    {
        if (operation == Operation && !HasEnded)
        {
            Stop(refused: null, time);
        }
    }

    public bool HasApproved(PlanApproval approval) => _thread
        .OfType<PlanApprovedEntry>()
        .Any(entry => entry.Header.Stage.Id == approval.Stage && entry.Revision == approval.Revision);

    /// <summary>Approves the finished plan, enters Implementation with the given ids and returns the stored plan.</summary>
    public Result<PlanEntry, ApprovePlanRefusal> Approve(
        PlanApproval approval, StageRunId nextStage, OperationId nextOperation, DateTimeOffset time)
    {
        if (approval.Stage != Stage.Id)
        {
            return _leftStages.Contains(approval.Stage) ? ApprovePlanRefusal.NoPlanWaiting : ApprovePlanRefusal.UnknownStage;
        }

        if (WaitingPlan() is not { } plan)
        {
            return ApprovePlanRefusal.NoPlanWaiting;
        }

        if (plan.Revision != approval.Revision)
        {
            return ApprovePlanRefusal.OtherRevision;
        }

        _thread.Add(new PlanApprovedEntry(Next(time, isSimulated: false), plan.Revision, approval.Operator));
        Enter(new StageDetails(nextStage, StageName.Implementation), nextOperation, time);
        return plan;
    }

    /// <summary>Stores an answer to the open question, or a note. A repeated message returns its first entry.</summary>
    public Result<ThreadEntry, SendMessageRefusal> Send(HumanMessage message, DateTimeOffset time)
    {
        if (_messages.TryGetValue(message.Id, out var sent))
        {
            return sent.Message == message
                ? sent.Entry
                : SendMessageRefusal.IdAlreadyUsed;
        }

        if (Refusal(message) is { } refusal)
        {
            return refusal;
        }

        var entry = Entry(message, time);
        _thread.Add(entry);
        _messages.Add(message.Id, (message, entry));

        return entry;
    }

    /// <summary>True from the moment an answer is stored until the agent has it.</summary>
    public bool AwaitsDelivery(QuestionId question) => _undelivered.Contains(question);

    public void MarkDelivered(QuestionId question) => _undelivered.Remove(question);

    private bool IsRequiredOutput(ThreadEntry entry) => Stage.Name switch
    {
        StageName.Planning => entry is PlanEntry,
        StageName.Implementation => entry is PatchEntry,
        _ => throw new UnreachableException($"No result is known for {Stage.Name}."),
    };

    /// <summary>Refuses the next output when it is too long or one too many. Returns null when it fits.</summary>
    private AgentOutputRefusal? RefuseOverLimit(
        string output, int maxLength, AgentOutputRefusal tooLong, DateTimeOffset time)
    {
        if (output.Length > maxLength)
        {
            return Refuse(tooLong, maxLength, time);
        }

        return StageThread.Count(entry => entry is QuestionEntry or PlanEntry or PatchEntry) < AgentOutputLimits.MaxOutputs
            ? null
            : Refuse(AgentOutputRefusal.TooManyOutputs, AgentOutputLimits.MaxOutputs, time);
    }

    private AgentOutputRefusal Refuse(AgentOutputRefusal refusal, int limit, DateTimeOffset time)
    {
        Stop(new RefusedOutput(refusal, limit), time);
        return refusal;
    }

    private void Stop(RefusedOutput? refused, DateTimeOffset time)
    {
        _openQuestion = null;
        _thread.Add(new AgentStoppedEntry(Next(time, isSimulated: false), refused));
    }

    private PlanEntry? WaitingPlan() => StageThread.Any(entry => entry is StageFinishedEntry)
        ? LastPlan()
        : null;

    private PlanEntry? LastPlan() => StageThread.OfType<PlanEntry>().LastOrDefault();

    private void Enter(StageDetails next, OperationId operation, DateTimeOffset time)
    {
        _leftStages.Add(Stage.Id);
        Stage = next;
        Operation = operation;
        _acceptedEvents = 0;
        _thread.Add(new StageEnteredEntry(Next(time, isSimulated: false)));
    }

    private SendMessageRefusal? Refusal(HumanMessage message)
    {
        if (message.Stage != Stage.Id)
        {
            return _leftStages.Contains(message.Stage) ? SendMessageRefusal.StageLeft : SendMessageRefusal.UnknownStage;
        }

        if (message.Question is { } question)
        {
            return question == _openQuestion ? null : SendMessageRefusal.QuestionNotOpen;
        }

        return StageThread.Count(entry => entry is NoteEntry or AnswerEntry) < MaxMessages ? null : SendMessageRefusal.TooManyMessages;
    }

    private ThreadEntry Entry(HumanMessage message, DateTimeOffset time)
    {
        if (message.Question is not { } question)
        {
            return new NoteEntry(Next(time, isSimulated: false), message.Text.Value);
        }

        _openQuestion = null;
        _undelivered.Add(question);
        return new AnswerEntry(Next(time, isSimulated: false), question, message.Text.Value);
    }

    private EntryHeader Next(DateTimeOffset time, bool isSimulated) => new(_thread.Count + 1, time, Stage, isSimulated);
}
