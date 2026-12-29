namespace OpenSDLC.Trials.WorkflowRuntime.Orchestration;

/// <summary>Something a handler needs did not answer. The host retries it twice.</summary>
public sealed class DependencyUnavailableException() : Exception("The dependency did not answer.");
