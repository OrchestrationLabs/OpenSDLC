namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>Why a workflow cannot be published.</summary>
public enum WorkflowRefusal
{
    RepeatedColumn,
    UnknownDestination,
    Loop,
    UnreachableColumn,
    NoAgent,
    NoTimeout,
}
