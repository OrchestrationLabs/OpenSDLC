namespace OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

/// <summary>How the stream of a reply ends.</summary>
internal enum ReplyEnding
{
    /// <summary>With a finish reason, the token counts and the end marker.</summary>
    Complete,

    /// <summary>The response closes normally, but the finish reason and everything after it are missing.</summary>
    WithoutFinish,

    /// <summary>The connection is cut in the middle of the response.</summary>
    Cut,
}
