namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

public enum RunEventKind
{
    StageEntered,
    ResultRecorded,
    Paused,
    Resumed,
    Finished,

    /// <summary>A message changed nothing. The detail says why.</summary>
    Ignored,
}
