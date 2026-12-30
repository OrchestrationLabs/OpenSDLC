namespace OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

/// <summary>What a probe changes in the configuration of OpenCode.</summary>
internal sealed record ServerSetup
{
    /// <summary>True lets OpenCode download its list of models, as it does by default.</summary>
    public bool DownloadsModels { get; init; }

    /// <summary>False leaves the prices of the fake model out of the configuration.</summary>
    public bool KnowsPrice { get; init; } = true;

    /// <summary>Text for a file that OpenCode adds to every system prompt.</summary>
    public string? Instructions { get; init; }

    /// <summary>False turns off the automatic shortening of a long session.</summary>
    public bool Shortens { get; init; } = true;

    /// <summary>The most model calls that one input may cause. Null sets no limit.</summary>
    public int? Steps { get; init; }
}
