using OpenSDLC.Trials.AgentRuntime.Support;
using OpenSDLC.Trials.AgentRuntime.Support.FakeModel;
using OpenSDLC.Trials.AgentRuntime.Support.OpenCode;

namespace OpenSDLC.Trials.AgentRuntime.Probes;

/// <summary>Probe 10. Collect the change as a patch that belongs to its base commit.</summary>
public sealed class PatchTests
{
    private const string TextEdits =
        "printf 'hello again\\n' > greeting.txt; rm farewell.txt; printf 'new\\n' > added.txt";

    private const string BinaryEdit = "printf '\\000\\001\\002' > data.bin";

    private const string Commit =
        "git add --all; git -c user.name=Agent -c user.email=agent@example.invalid commit --quiet --message=Agent";

    [Fact]
    public async Task ThePatchFromOpenCodeRebuildsATextChangeButDoesNotNameItsBase()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs(TextEdits), ModelReply.Says("Done"));
        var baseCommit = await BaseCommitAsync(trial);
        await RunCommandAsync(trial);

        var patch = await PatchAsync(trial);

        Assert.True(await RebuildsAsync(trial, baseCommit, patch));
        Assert.DoesNotContain(baseCommit, patch, StringComparison.Ordinal);
        Assert.DoesNotContain(baseCommit, (await trial.Client.GetAsync("/vcs")).Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABinaryFileMakesThePatchFromOpenCodeUselessButNotADiffFromTheBase()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs($"{TextEdits}; {BinaryEdit}"), ModelReply.Says("Done"));
        var baseCommit = await BaseCommitAsync(trial);
        await RunCommandAsync(trial);
        var fromOpenCode = await PatchAsync(trial);
        await trial.Workspace.GitAsync("add", "--all");
        var fromBase = await trial.Workspace.GitAsync("diff", "--binary", "--cached", baseCommit);

        Assert.True(await RebuildsAsync(trial, baseCommit, fromBase));
        Assert.Contains("Binary files /dev/null and b/data.bin differ", fromOpenCode, StringComparison.Ordinal);
        Assert.False(await RebuildsAsync(trial, baseCommit, fromOpenCode));
    }

    [Fact]
    public async Task AfterACommitByTheAgentOnlyADiffFromTheBaseShowsTheChange()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs($"{TextEdits}; {Commit}"), ModelReply.Says("Done"));
        var baseCommit = await BaseCommitAsync(trial);
        await RunCommandAsync(trial);

        var fromOpenCode = await PatchAsync(trial);
        var fromBase = await trial.Workspace.GitAsync("diff", "--binary", baseCommit);

        Assert.Empty(fromOpenCode);
        Assert.Contains("+hello again", fromBase, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheSessionDiffIsEmptyUnlessItNamesTheMessage()
    {
        await using var trial = await Trial.StartAsync(ModelReply.Runs(TextEdits), ModelReply.Says("Done"));
        var session = await RunCommandAsync(trial);
        var message = (await trial.Client.MessagesAsync(session))[0].Id;
        await Wait.UntilAsync("the message has its diff", async () =>
            (await trial.Client.GetAsync($"/session/{session}/diff?messageID={message}")).Json.GetArrayLength() == 3);

        Assert.Equal("[]", (await trial.Client.GetAsync($"/session/{session}/diff")).Text);
    }

    private static async Task<string> RunCommandAsync(Trial trial)
    {
        var session = await trial.Client.CreateSessionAsync();
        await trial.Client.PromptAsync(session, "Synthetic work");
        await trial.Client.DecideAsync(await trial.Client.WaitForRequestAsync("permission", session), "once");
        await trial.Client.WaitForIdleAsync(session, agentMessages: 2);
        return session;
    }

    private static async Task<string> BaseCommitAsync(Trial trial) =>
        (await trial.Workspace.GitAsync("rev-parse", "HEAD")).Trim();

    private static async Task<string> PatchAsync(Trial trial) => (await trial.Client.GetAsync("/vcs/diff/raw")).Text;

    /// <summary>Applies the patch to a clean base and compares every file with the agent's result.</summary>
    private static async Task<bool> RebuildsAsync(Trial trial, string baseCommit, string patch)
    {
        await trial.Workspace.GitAsync("add", "--all");
        var expected = await trial.Workspace.GitAsync("write-tree");
        var file = Path.Combine(trial.Workspace.Root, "change.patch");
        await File.WriteAllTextAsync(file, patch, TestContext.Current.CancellationToken);
        await trial.Workspace.GitAsync("reset", "--quiet", "--hard", baseCommit);
        var applied = await trial.Workspace.TryGitAsync("apply", "--index", file) is not null;
        return applied && await trial.Workspace.GitAsync("write-tree") == expected;
    }
}
