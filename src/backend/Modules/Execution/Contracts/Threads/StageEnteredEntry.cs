namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The run moved to this stage after the one before it was approved.</summary>
public sealed record StageEnteredEntry(EntryHeader Header) : ThreadEntry(Header);
