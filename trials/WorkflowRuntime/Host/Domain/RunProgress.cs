using System.Text.Json.Serialization;

namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>
/// Where one run is in its pinned workflow. A method returns the stage to start, or null when none starts.
/// </summary>
public sealed class RunProgress
{
    [JsonInclude]
    public int WorkflowVersion { get; private set; }

    [JsonInclude]
    public RunStatus Status { get; private set; }

    [JsonInclude]
    public string Column { get; private set; } = "";

    /// <summary>The current try at the current column. Resuming unfinished work starts a new one.</summary>
    [JsonInclude]
    public Guid Attempt { get; private set; }

    /// <summary>The results of the current attempt by agent number.</summary>
    [JsonInclude]
    public Dictionary<int, string> Results { get; private set; } = [];

    [JsonInclude]
    public List<RunEvent> Events { get; private set; } = [];

    public static (RunProgress Progress, StageStart Start) Begin(Workflow workflow, DateTimeOffset now)
    {
        var progress = new RunProgress { WorkflowVersion = workflow.Version };
        return (progress, progress.Enter(workflow.First, now));
    }

    /// <summary>True while the run still needs this agent's result in this attempt.</summary>
    public bool Needs(Guid attempt, int agent) =>
        attempt == Attempt && Status != RunStatus.Finished && !Results.ContainsKey(agent);

    /// <summary>Records one agent's result. The last one moves a running card on; a paused card waits for a person.</summary>
    public StageStart? Complete(AgentResult result, Workflow workflow, DateTimeOffset now)
    {
        if (IsStale(result.Attempt, $"Result of agent {result.Agent}.", now))
        {
            return null;
        }

        if (result.Agent < 1 || result.Agent > workflow.Find(Column).Agents)
        {
            Add(RunEventKind.Ignored, $"Agent {result.Agent} has no assignment.", now);
            return null;
        }

        if (!Results.TryAdd(result.Agent, result.Text))
        {
            Add(RunEventKind.Ignored, $"Agent {result.Agent} already has a result.", now);
            return null;
        }

        Add(RunEventKind.ResultRecorded, $"Agent {result.Agent}", now);
        return Status == RunStatus.Running ? Advance(workflow, now) : null;
    }

    /// <summary>Pauses the run with the reason, unless the attempt is over or the run already stopped.</summary>
    public void Pause(Guid attempt, string reason, DateTimeOffset now)
    {
        if (IsStale(attempt, reason, now))
        {
            return;
        }

        if (Status != RunStatus.Running)
        {
            Add(RunEventKind.Ignored, $"{reason} The run is already {Status}.", now);
            return;
        }

        Status = RunStatus.Paused;
        Add(RunEventKind.Paused, reason, now);
    }

    /// <summary>Moves a paused card on when every result arrived. Otherwise it starts a new attempt.</summary>
    public StageStart? Resume(Guid attempt, Workflow workflow, DateTimeOffset now)
    {
        if (IsStale(attempt, "Resume.", now))
        {
            return null;
        }

        if (Status != RunStatus.Paused)
        {
            Add(RunEventKind.Ignored, $"Resume. The run is {Status}.", now);
            return null;
        }

        Status = RunStatus.Running;
        Add(RunEventKind.Resumed, null, now);
        var column = workflow.Find(Column);
        return Results.Count == column.Agents ? Advance(workflow, now) : Enter(column, now);
    }

    private StageStart? Advance(Workflow workflow, DateTimeOffset now)
    {
        var column = workflow.Find(Column);

        if (Results.Count < column.Agents)
        {
            return null;
        }

        if (column.Next is { } next)
        {
            return Enter(workflow.Find(next), now);
        }

        Status = RunStatus.Finished;
        Add(RunEventKind.Finished, null, now);
        return null;
    }

    private StageStart Enter(Column column, DateTimeOffset now)
    {
        Column = column.Name;
        Attempt = Guid.NewGuid();
        Results = [];
        Add(RunEventKind.StageEntered, null, now);
        return new StageStart(column.Name, Attempt, column.Agents, column.Timeout);
    }

    private bool IsStale(Guid attempt, string what, DateTimeOffset now)
    {
        if (attempt == Attempt && Status != RunStatus.Finished)
        {
            return false;
        }

        var why = attempt == Attempt ? "The run is finished." : "The attempt is no longer current.";
        Events.Add(new RunEvent(RunEventKind.Ignored, Column, attempt, $"{why} {what}", now));
        return true;
    }

    private void Add(RunEventKind kind, string? detail, DateTimeOffset now) =>
        Events.Add(new RunEvent(kind, Column, Attempt, detail, now));
}
