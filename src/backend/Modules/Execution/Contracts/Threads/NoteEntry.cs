namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>A person wrote a note. It starts and approves nothing.</summary>
public sealed record NoteEntry(EntryHeader Header, string Text) : ThreadEntry(Header);
