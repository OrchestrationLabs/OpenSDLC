namespace OpenSDLC.Modules.Execution.Contracts.Approvals;

/// <summary>Why a plan was not approved.</summary>
public enum ApprovePlanRefusal
{
    /// <summary>The run or its stage is not known.</summary>
    UnknownStage,

    /// <summary>The agent still works on the plan, or the stage has none to approve.</summary>
    NoPlanWaiting,

    /// <summary>The plan that waits has another revision.</summary>
    OtherRevision,
}
