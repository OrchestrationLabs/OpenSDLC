namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>A person approved this plan revision.</summary>
public sealed record PlanApprovedEntry(EntryHeader Header, int Revision) : ThreadEntry(Header);
