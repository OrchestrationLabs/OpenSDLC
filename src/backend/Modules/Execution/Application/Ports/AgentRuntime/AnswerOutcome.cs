namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>What happened to an answer.</summary>
internal enum AnswerOutcome
{
    Accepted,

    /// <summary>The question already has an answer. The first one stands.</summary>
    AlreadyAnswered,

    /// <summary>The attempt has no such question, or it ended before the answer.</summary>
    NoOpenQuestion,
}
