namespace OpenSDLC.Modules.Execution.Domain.Rules;

/// <summary>The longest output of an agent that a run takes, in UTF-16 code units. Longer output is refused as a whole.</summary>
internal static class AgentOutputLimits
{
    public const int MaxQuestionLength = 4_000;

    public const int MaxPlanLength = 20_000;

    public const int MaxPatchLength = 100_000;
}
