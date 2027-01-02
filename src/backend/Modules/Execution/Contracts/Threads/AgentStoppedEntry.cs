namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The agent stopped before it finished this stage, because its output was refused or because of an error.</summary>
public sealed record AgentStoppedEntry(EntryHeader Header, RefusedOutput? Refused) : ThreadEntry(Header);
