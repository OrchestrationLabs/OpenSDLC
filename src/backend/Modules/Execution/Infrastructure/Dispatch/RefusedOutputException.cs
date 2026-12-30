namespace OpenSDLC.Modules.Execution.Infrastructure.Dispatch;

/// <summary>The run refused what the agent handed over, so its work ends.</summary>
internal sealed class RefusedOutputException() : Exception("The run refused the output of the agent.");
