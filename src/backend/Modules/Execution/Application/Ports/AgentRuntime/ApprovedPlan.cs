namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>The exact plan revision an operator approved. The caller checks the approval first.</summary>
internal sealed record ApprovedPlan(int Revision, string Text);
