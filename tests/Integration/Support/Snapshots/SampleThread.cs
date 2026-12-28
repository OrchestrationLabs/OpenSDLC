using System.Text.Json.Serialization;

namespace OpenSDLC.IntegrationTests.Support.Snapshots;

/// <summary>A contract with every kind of field that the snapshot must follow.</summary>
internal sealed record SampleThread(
    Guid Id,
    [property: JsonPropertyName("sent_by")] string? Author,
    IReadOnlyList<SamplePart> Parts,
    IReadOnlyDictionary<string, int> Labels,
    IReadOnlyList<SampleThread>? Replies);
