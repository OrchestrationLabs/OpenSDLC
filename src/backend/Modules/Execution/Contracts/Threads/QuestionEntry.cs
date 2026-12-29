namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The agent asked a question and waits for the answer.</summary>
public sealed record QuestionEntry(EntryHeader Header, QuestionId Question, string Prompt) : ThreadEntry(Header);
