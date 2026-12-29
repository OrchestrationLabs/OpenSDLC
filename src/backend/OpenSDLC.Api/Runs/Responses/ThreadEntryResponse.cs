namespace OpenSDLC.Api.Runs.Responses;

/// <summary>One entry of a run's conversation. The kind says which optional fields are set.</summary>
public sealed record ThreadEntryResponse(ThreadEntryKind Kind, string? Text)
{
    public required int Sequence { get; init; }

    public required DateTimeOffset Time { get; init; }

    public required StageResponse Stage { get; init; }

    public required bool IsSimulated { get; init; }

    public Guid? QuestionId { get; init; }

    public int? Revision { get; init; }
}
