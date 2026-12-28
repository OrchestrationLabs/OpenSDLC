namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>The outcome of adding a project. Exactly one of the stored project and the refusal is set.</summary>
public sealed class AddProjectResult
{
    private AddProjectResult(ProjectDetails? project, AddProjectRefusal? refusal)
    {
        Project = project;
        Refusal = refusal;
    }

    public ProjectDetails? Project { get; }

    public AddProjectRefusal? Refusal { get; }

    public static AddProjectResult Added(ProjectDetails project) => new(project, null);

    public static AddProjectResult Refused(AddProjectRefusal refusal) => new(null, refusal);
}
