using System.Text.Json.Serialization;

namespace OpenSDLC.Api.Runs.Responses;

/// <summary>What an entry of the conversation is.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ThreadEntryKind>))]
public enum ThreadEntryKind
{
    [JsonStringEnumMemberName("plan")]
    Plan,

    [JsonStringEnumMemberName("question")]
    Question,

    [JsonStringEnumMemberName("answer")]
    Answer,

    [JsonStringEnumMemberName("note")]
    Note,

    [JsonStringEnumMemberName("stageFinished")]
    StageFinished,

    [JsonStringEnumMemberName("planApproved")]
    PlanApproved,

    [JsonStringEnumMemberName("stageEntered")]
    StageEntered,

    [JsonStringEnumMemberName("patch")]
    Patch,

    [JsonStringEnumMemberName("agentStopped")]
    AgentStopped,
}
