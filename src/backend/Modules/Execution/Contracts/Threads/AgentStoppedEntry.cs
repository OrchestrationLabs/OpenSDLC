namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The agent stopped with an error before it finished this stage.</summary>
public sealed record AgentStoppedEntry(EntryHeader Header) : ThreadEntry(Header);
