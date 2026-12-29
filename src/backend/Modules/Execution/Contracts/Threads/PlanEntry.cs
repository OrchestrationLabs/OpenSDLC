namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The agent proposed a plan. A higher revision replaces a lower one.</summary>
public sealed record PlanEntry(EntryHeader Header, int Revision, string Text) : ThreadEntry(Header);
