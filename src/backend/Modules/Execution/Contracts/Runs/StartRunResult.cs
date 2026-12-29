namespace OpenSDLC.Modules.Execution.Contracts.Runs;

/// <summary>The outcome of starting a run. Exactly one of the run and the refusal is set.</summary>
public sealed class StartRunResult
{
    private StartRunResult(RunDetails? run, StartRunRefusal? refusal)
    {
        Run = run;
        Refusal = refusal;
    }

    public RunDetails? Run { get; }

    public StartRunRefusal? Refusal { get; }

    public static StartRunResult Started(RunDetails run) => new(run, null);

    public static StartRunResult Refused(StartRunRefusal refusal) => new(null, refusal);
}
