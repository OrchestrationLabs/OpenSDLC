using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Support;

/// <summary>Everything one probe needs: a throwaway repository, a fake model and a real OpenCode server.</summary>
internal sealed class Trial : IAsyncDisposable
{
    private readonly IReadOnlyDictionary<string, string> _environment;

    private Trial(Workspace workspace, FakeModelServer model, RefusingProxy proxy, ServerSetup setup)
    {
        (Workspace, Model, Proxy) = (workspace, model, proxy);
        var instructions = Path.Combine(workspace.Root, "instructions.md");
        File.WriteAllText(instructions, setup.Instructions);
        var content = ServerConfiguration.Content(setup, model.Address, instructions);
        var environment = ServerConfiguration.Environment(workspace, new Uri(proxy.Address), content);
        _environment = setup.DownloadsModels
            ? environment
            : new Dictionary<string, string>(environment, StringComparer.Ordinal) { ["OPENCODE_DISABLE_MODELS_FETCH"] = "1" };
    }

    public Workspace Workspace { get; }

    public FakeModelServer Model { get; }

    public RefusingProxy Proxy { get; }

    public OpenCodeServer Server { get; private set; } = null!;

    public OpenCodeClient Client { get; private set; } = null!;

    /// <summary>Starts a trial whose model gives these replies in turn and then repeats the last one.</summary>
    public static Task<Trial> StartAsync(params ModelReply[] replies) => StartAsync(new ServerSetup(), replies);

    /// <inheritdoc cref="StartAsync(ModelReply[])" />
    public static async Task<Trial> StartAsync(ServerSetup setup, params ModelReply[] replies)
    {
        var model = await FakeModelServer.StartAsync(turn => replies[Math.Min(turn, replies.Length - 1)]);
        var trial = new Trial(await Workspace.CreateAsync(), model, new RefusingProxy(), setup);
        await trial.StartServerAsync();
        return trial;
    }

    /// <summary>Starts OpenCode again on the same files, after the probe stopped it.</summary>
    public async Task RestartServerAsync()
    {
        Client.Dispose();
        await Server.DisposeAsync();
        await StartServerAsync();
    }

    /// <summary>Replaces the client, as if OpenSDLC itself had restarted.</summary>
    public void RestartClient()
    {
        Client.Dispose();
        Client = new OpenCodeClient(Server.Address);
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await Server.DisposeAsync();
        await Model.DisposeAsync();
        await Proxy.DisposeAsync();
        Workspace.Dispose();
    }

    private async Task StartServerAsync()
    {
        Server = await OpenCodeServer.StartAsync(Workspace.Repository, _environment);
        Client = new OpenCodeClient(Server.Address);
    }
}
