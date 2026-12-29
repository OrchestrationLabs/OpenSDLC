namespace OpenSDLC.Trials.WorkflowRuntime.Tests.Support;

/// <summary>Columns as an operator writes them.</summary>
internal static class Columns
{
    public const string Plan = "Plan";
    public const string Build = "Build";

    /// <summary>Two columns with one agent each.</summary>
    public const string PlanThenBuild =
        """
        [
          { "name": "Plan", "next": "Build", "agents": 1, "timeout": "00:01:00" },
          { "name": "Build", "next": null, "agents": 1, "timeout": "00:01:00" }
        ]
        """;

    /// <summary>The first column gives its agent only a short time.</summary>
    public const string ImpatientPlanThenBuild =
        """
        [
          { "name": "Plan", "next": "Build", "agents": 1, "timeout": "00:00:06" },
          { "name": "Build", "next": null, "agents": 1, "timeout": "00:01:00" }
        ]
        """;

    /// <summary>Twenty agents work in the first column at the same time.</summary>
    public const string PlanByTwentyThenBuild =
        """
        [
          { "name": "Plan", "next": "Build", "agents": 20, "timeout": "00:01:00" },
          { "name": "Build", "next": null, "agents": 1, "timeout": "00:01:00" }
        ]
        """;

    /// <summary>Two agents work in the first column at the same time.</summary>
    public const string PlanByTwoThenBuild =
        """
        [
          { "name": "Plan", "next": "Build", "agents": 2, "timeout": "00:01:00" },
          { "name": "Build", "next": null, "agents": 1, "timeout": "00:01:00" }
        ]
        """;
}
