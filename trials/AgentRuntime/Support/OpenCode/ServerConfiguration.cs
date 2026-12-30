using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

/// <summary>The whole environment OpenCode starts with. Nothing is inherited from the machine.</summary>
internal static class ServerConfiguration
{
    public const string UserName = "opencode";
    public const string Password = "synthetic-server-password";
    public const string Agent = "build";
    public const string Provider = "fake";
    public const string Model = "fake-model";
    public const int ContextLimit = 100_000;
    public const string DummyKey = "synthetic-model-key";

    private const string On = "1";

    public static IReadOnlyDictionary<string, string> Environment(Workspace workspace, Uri proxy, string content) =>
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["HOME"] = workspace.Home,
            ["TMPDIR"] = workspace.Temporary,
            ["PATH"] = Installation.SearchPath,
            ["HTTP_PROXY"] = proxy.OriginalString,
            ["HTTPS_PROXY"] = proxy.OriginalString,
            ["NO_PROXY"] = "127.0.0.1",
            ["OPENCODE_CONFIG_CONTENT"] = content,
            ["OPENCODE_SERVER_PASSWORD"] = Password,
            ["OPENCODE_DISABLE_AUTOUPDATE"] = On,
            ["OPENCODE_DISABLE_PROJECT_CONFIG"] = On,
            ["OPENCODE_DISABLE_LSP_DOWNLOAD"] = On,
        };

    /// <summary>The configuration: one fake provider, no update, no sharing, and a person decides on every edit and command.</summary>
    public static string Content(ServerSetup setup, string modelAddress, string instructionsFile) =>
        JsonSerializer.Serialize(new
        {
            autoupdate = false,
            share = "disabled",
            enabled_providers = new[] { Provider },
            model = $"{Provider}/{Model}",
            small_model = $"{Provider}/{Model}",
            instructions = setup.Instructions is null ? [] : new[] { instructionsFile },
            agent = setup.Steps is null ? new Dictionary<string, object>() : new() { [Agent] = new { steps = setup.Steps } },
            compaction = new { auto = setup.Shortens },
            permission = new Dictionary<string, string> { ["*"] = "ask", ["read"] = "allow", ["question"] = "allow" },
            provider = new Dictionary<string, object> { [Provider] = ProviderEntry(setup, modelAddress) },
        });

    private static object ProviderEntry(ServerSetup setup, string address)
    {
        var limit = new { context = ContextLimit, output = 4_000 };
        object model = setup.KnowsPrice
            ? new { tool_call = true, limit, cost = new { input = 1, output = 2 } }
            : new { tool_call = true, limit };

        return new
        {
            npm = "@ai-sdk/openai-compatible",
            options = new { baseURL = address, apiKey = DummyKey },
            models = new Dictionary<string, object> { [Model] = model },
        };
    }
}
