namespace OpenSDLC.Modules.Execution.Contracts.Runs;

/// <summary>Why a run was not removed.</summary>
public enum RemoveRunRefusal
{
    /// <summary>No run has this id.</summary>
    UnknownRun,

    /// <summary>An agent still works on the run, or it waits for the operator.</summary>
    NotFinished,
}
