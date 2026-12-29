namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>A person answered a question.</summary>
public sealed record AnswerEntry(EntryHeader Header, QuestionId Question, string Text) : ThreadEntry(Header);
