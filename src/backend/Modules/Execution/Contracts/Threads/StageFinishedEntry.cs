namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The agent finished its work in this stage.</summary>
public sealed record StageFinishedEntry(EntryHeader Header) : ThreadEntry(Header);
