using Microsoft.Extensions.Logging;

namespace OpenSDLC.Modules.Execution.Infrastructure.Dispatch;

/// <summary>What the dispatcher logs. It names a failure by its type, never by its text.</summary>
internal static partial class DispatchLog
{
    private static readonly Func<ILogger, Guid, IDisposable?> RunScope = LoggerMessage.DefineScope<Guid>("Run {RunId}");

    /// <summary>Tags every line logged until the scope ends with the run.</summary>
    public static IDisposable? BeginRun(ILogger logger, Guid runId) => RunScope(logger, runId);

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "The agent of run {RunId} stopped with {ErrorType}.")]
    public static partial void AgentFailed(ILogger logger, Guid runId, string errorType);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "The agent of run {RunId} started.")]
    public static partial void AgentStarted(ILogger logger, Guid runId);

    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "The agent of run {RunId} finished.")]
    public static partial void AgentFinished(ILogger logger, Guid runId);
}
