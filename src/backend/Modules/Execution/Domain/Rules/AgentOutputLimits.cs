namespace OpenSDLC.Modules.Execution.Domain.Rules;

/// <summary>How much output of an agent a run takes. Lengths are in UTF-16 code units. Output over a limit is refused as a whole.</summary>
internal static class AgentOutputLimits
{
    /// <summary>The most questions, plans and patches of one stage together.</summary>
    public const int MaxOutputs = 50;

    public const int MaxQuestionLength = 4_000;

    public const int MaxPlanLength = 20_000;

    public const int MaxPatchLength = 100_000;
}
