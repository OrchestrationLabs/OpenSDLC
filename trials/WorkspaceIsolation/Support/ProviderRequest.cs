namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>One request that reached the mock provider.</summary>
internal sealed record ProviderRequest(string Path, string Authorization);
