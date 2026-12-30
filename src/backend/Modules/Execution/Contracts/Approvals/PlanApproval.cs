using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Modules.Execution.Contracts.Approvals;

/// <summary>An operator's approval of one exact plan revision of one stage. It approves nothing else.</summary>
public sealed record PlanApproval(RunId Run, StageRunId Stage, int Revision, OperatorId Operator);
