namespace OpenSDLC.Modules.Projects.Contracts;

/// <summary>Why a project was not added.</summary>
public enum AddProjectRefusal
{
    /// <summary>The name is missing, holds a NUL or is longer than <see cref="IProjectsApi.MaxNameLength"/>.</summary>
    NameNotAllowed,
}
