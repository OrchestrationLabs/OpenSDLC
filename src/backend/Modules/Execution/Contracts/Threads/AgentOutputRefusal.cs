namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>Why the output of an agent was refused.</summary>
public enum AgentOutputRefusal
{
    PlanTooLong,

    PatchTooLong,

    QuestionTooLong,

    TooManyOutputs,
}
