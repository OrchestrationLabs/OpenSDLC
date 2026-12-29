namespace OpenSDLC.Modules.Execution.Infrastructure.Dispatch;

/// <summary>The agent's events ended before it completed the work.</summary>
internal sealed class UnfinishedWorkException() : Exception("The agent ended before it completed the work.");
