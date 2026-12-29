using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts.Approvals;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.ApprovePlan;

/// <summary>What became of an approval, and the work it starts. A repeated approval starts none.</summary>
internal sealed record DecidedApproval(Result<RunDetails, ApprovePlanRefusal> Result, PatchAssignment? Assignment);
