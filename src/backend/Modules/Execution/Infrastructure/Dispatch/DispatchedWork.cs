using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime.Assignments;
using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Modules.Execution.Infrastructure.Dispatch;

/// <summary>An assignment that waits for the agent.</summary>
internal sealed record DispatchedWork(RunId Run, AgentAssignment Assignment);
