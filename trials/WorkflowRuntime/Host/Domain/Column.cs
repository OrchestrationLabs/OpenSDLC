namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>One column an operator defined: how many agents work in it, how long to wait for them, and where the card goes next.</summary>
public sealed record Column(string Name, string? Next, int Agents, TimeSpan Timeout);
