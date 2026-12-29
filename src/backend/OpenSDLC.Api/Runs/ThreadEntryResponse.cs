using System.Diagnostics;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Api.Runs;

/// <summary>One entry of a run's conversation. The kind says which optional fields are set.</summary>
public sealed record ThreadEntryResponse(ThreadEntryKind Kind, string? Text)
{
    public required int Sequence { get; init; }

    public required DateTimeOffset Time { get; init; }

    public required StageResponse Stage { get; init; }

    public required bool IsSimulated { get; init; }

    public Guid? QuestionId { get; init; }

    public int? Revision { get; init; }

    internal static ThreadEntryResponse From(ThreadEntry entry) => entry switch
    {
        PlanEntry plan => Create(ThreadEntryKind.Plan, plan.Text, plan) with { Revision = plan.Revision },
        QuestionEntry asked => Create(ThreadEntryKind.Question, asked.Prompt, asked) with
        {
            QuestionId = asked.Question.Value,
        },
        AnswerEntry answer => Create(ThreadEntryKind.Answer, answer.Text, answer) with
        {
            QuestionId = answer.Question.Value,
        },
        NoteEntry note => Create(ThreadEntryKind.Note, note.Text, note),
        StageFinishedEntry finished => Create(ThreadEntryKind.StageFinished, null, finished),
        _ => throw new UnreachableException($"No response for {entry.GetType().Name}."),
    };

    private static ThreadEntryResponse Create(ThreadEntryKind kind, string? text, ThreadEntry entry) => new(kind, text)
    {
        Sequence = entry.Header.Sequence,
        Time = entry.Header.Time,
        Stage = StageResponse.From(entry.Header.Stage),
        IsSimulated = entry.Header.IsSimulated,
    };
}
