using OpenSDLC.Modules.Execution.Contracts.Approvals;

namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>The operator approved this plan revision.</summary>
public sealed record PlanApprovedEntry(EntryHeader Header, int Revision, OperatorId Operator) : ThreadEntry(Header);
