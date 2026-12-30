namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>What one agent of one attempt produced.</summary>
public sealed record AgentResult(Guid Attempt, int Agent, string Text);
