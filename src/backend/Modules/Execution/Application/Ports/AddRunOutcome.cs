namespace OpenSDLC.Modules.Execution.Application.Ports;

/// <summary>What happened to a run that was added.</summary>
internal enum AddRunOutcome
{
    Added,

    /// <summary>A run with this id is already there. It was not changed.</summary>
    AlreadyThere,

    /// <summary>No more runs fit.</summary>
    Full,
}
