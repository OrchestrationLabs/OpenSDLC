namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>What happened to a request to stop.</summary>
internal enum CancelOutcome
{
    /// <summary>The agent confirmed that it stopped.</summary>
    Stopped,

    /// <summary>The work had already completed or stopped.</summary>
    AlreadyEnded,

    /// <summary>The runtime knows no such work.</summary>
    UnknownOperation,
}
