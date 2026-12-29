using System.Text.Json.Serialization;

namespace OpenSDLC.IntegrationTests.Support.Snapshots;

/// <summary>An enum that is written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SampleState>))]
internal enum SampleState
{
    Open,

    [JsonStringEnumMemberName("done")]
    Closed,
}
