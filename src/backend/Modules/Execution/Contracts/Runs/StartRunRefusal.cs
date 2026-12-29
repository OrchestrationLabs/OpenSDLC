namespace OpenSDLC.Modules.Execution.Contracts.Runs;

/// <summary>Why a run was not started.</summary>
public enum StartRunRefusal
{
    /// <summary>The objective is missing, holds a NUL or is too long.</summary>
    ObjectiveNotAllowed,

    /// <summary>Another run with another objective has this id.</summary>
    IdAlreadyUsed,

    /// <summary>No more runs fit.</summary>
    TooManyRuns,
}
