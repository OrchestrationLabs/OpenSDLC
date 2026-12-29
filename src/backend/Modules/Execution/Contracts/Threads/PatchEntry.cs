namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The agent proposed a change as a unified diff. Nothing was applied.</summary>
public sealed record PatchEntry(EntryHeader Header, string Patch) : ThreadEntry(Header);
