namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

/// <summary>One assignment as the agent remembers it.</summary>
internal sealed record Assignment(string Stage, Guid Attempt, int Agent, int Deliveries);
