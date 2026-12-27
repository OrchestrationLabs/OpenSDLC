using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Modules.Projects.Contracts;

namespace OpenSDLC.Api.Projects;

/// <summary>Adds a project and reads it back. The first record the API stores.</summary>
public static class ProjectEndpoints
{
    public const string Path = "/projects";

    /// <summary>The connection string the host reads. Aspire names the database the same.</summary>
    public const string ConnectionName = "opensdlc";

    public const string NameField = "name";

    internal static IEndpointRouteBuilder MapProjects(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Path, AddAsync);
        endpoints.MapGet($"{Path}/{{id:guid}}", FindAsync);
        return endpoints;
    }

    private static async Task<Results<Created<ProjectResponse>, ValidationProblem>> AddAsync(
        AddProjectRequest request, IProjectCatalog catalog, CancellationToken cancellation)
    {
        var project = await catalog.AddAsync(request.Name, cancellation);

        return project is null
            ? TypedResults.ValidationProblem(NameProblem())
            : TypedResults.Created($"{Path}/{project.Id.Value}", Describe(project));
    }

    private static async Task<Results<Ok<ProjectResponse>, NotFound>> FindAsync(
        Guid id, IProjectCatalog catalog, CancellationToken cancellation)
    {
        var project = await catalog.FindAsync(new ProjectId(id), cancellation);

        return project is null ? TypedResults.NotFound() : TypedResults.Ok(Describe(project));
    }

    private static ProjectResponse Describe(ProjectDetails project) => new(project.Id.Value, project.Name);

    private static Dictionary<string, string[]> NameProblem() => new(StringComparer.Ordinal)
    {
        [NameField] = [$"Give the project a name of 1 to {ProjectsModule.MaxNameLength} characters."],
    };
}
