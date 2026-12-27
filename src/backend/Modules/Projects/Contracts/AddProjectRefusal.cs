namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>Why a project was not added.</summary>
public enum AddProjectRefusal
{
    /// <summary>The name is missing or longer than <see cref="ProjectLimits.MaxNameLength"/>.</summary>
    NameNotAllowed,
}
