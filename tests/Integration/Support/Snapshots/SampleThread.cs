using System.Text.Json.Serialization;

namespace OpenSDLC.IntegrationTests.Support.Snapshots;

/// <summary>A contract with every kind of field that the snapshot must follow.</summary>
internal sealed record SampleThread(
    Guid Id,
    [property: JsonPropertyName("sent_by")] string? Author,
    IReadOnlyList<SamplePart?> Parts,
    string?[] Tags,
    IReadOnlyDictionary<string, int?> Labels,
    SampleState State)
{
    public required string Title { get; init; }

    public IReadOnlyList<SampleThread>? Replies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    [JsonIgnore]
    public string Draft { get; init; } = string.Empty;
}
