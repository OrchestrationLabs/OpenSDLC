namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>How a command ended and what it wrote.</summary>
internal sealed record CommandResult(int ExitCode, string Output, string Error)
{
    public bool Succeeded => ExitCode == 0;

    /// <summary>Fails the test unless the command succeeded. Returns its output.</summary>
    public string Required()
    {
        Assert.True(Succeeded, $"Exit code {ExitCode}: {Error}{Output}");
        return Output;
    }
}
