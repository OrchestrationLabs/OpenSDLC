using System.Diagnostics;
using System.Globalization;
using OpenSDLC.Api.Runs.Responses;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Api.Runs;

/// <summary>Turns each kind of conversation entry into its response.</summary>
internal static class ThreadEntryMapping
{
    public static ThreadEntryResponse ToResponse(this ThreadEntry entry) => entry switch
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
        PlanApprovedEntry approved => Create(ThreadEntryKind.PlanApproved, null, approved) with
        {
            Revision = approved.Revision,
        },
        StageEnteredEntry entered => Create(ThreadEntryKind.StageEntered, null, entered),
        PatchEntry proposed => Create(ThreadEntryKind.Patch, proposed.Patch, proposed),
        AgentStoppedEntry stopped => Create(ThreadEntryKind.AgentStopped, stopped.Refused?.Explain(), stopped),
        _ => throw new UnreachableException($"No response for {entry.GetType().Name}."),
    };

    private static string Explain(this RefusedOutput refused) => refused.Refusal switch
    {
        AgentOutputRefusal.PlanTooLong => TooLong("plan", refused.MaxLength),
        AgentOutputRefusal.PatchTooLong => TooLong("patch", refused.MaxLength),
        AgentOutputRefusal.QuestionTooLong => TooLong("question", refused.MaxLength),
        _ => throw new UnreachableException($"No words for the refusal '{refused.Refusal}'."),
    };

    private static string TooLong(string output, int maxLength) => string.Create(
        CultureInfo.InvariantCulture,
        $"The {output} was refused, because it is longer than {maxLength:N0} characters. Nothing of it was kept.");

    private static ThreadEntryResponse Create(ThreadEntryKind kind, string? text, ThreadEntry entry) => new(kind, text)
    {
        Sequence = entry.Header.Sequence,
        Time = entry.Header.Time,
        Stage = entry.Header.Stage.ToResponse(),
        IsSimulated = entry.Header.IsSimulated,
    };
}
