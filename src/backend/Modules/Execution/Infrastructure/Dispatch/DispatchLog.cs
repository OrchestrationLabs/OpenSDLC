using Microsoft.Extensions.Logging;

namespace OpenSDLC.Modules.Execution.Infrastructure.Dispatch;

internal static partial class DispatchLog
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "The agent of run {RunId} stopped with an error.")]
    public static partial void AgentFailed(ILogger logger, Guid runId, Exception exception);
}
