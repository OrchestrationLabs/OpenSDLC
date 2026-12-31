namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>Who runs a command inside the sandbox.</summary>
public enum Actor
{
    /// <summary>The process that the gateway starts.</summary>
    Worker,

    /// <summary>A process that the worker starts in a session of its own, outside the worker's process group.</summary>
    Child,
}
