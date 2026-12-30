namespace OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

/// <summary>The token counts a provider sends. The prompt count includes the cached tokens.</summary>
internal sealed record ModelUsage(int Prompt, int Completion, int Cached);
