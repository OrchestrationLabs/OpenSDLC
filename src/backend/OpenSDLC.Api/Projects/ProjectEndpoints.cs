using Microsoft.AspNetCore.Http.HttpResults;
using OpenSDLC.Modules.Projects.Contracts;

namespace OpenSDLC.Api.Projects;

/// <summary>Adds a project and reads it back.</summary>
public static class ProjectEndpoints
{
    public const string Path = "/projects";

    private const string ProjectPath = $"{Path}/{{id:guid}}";

    public const string NameField = "name";

    internal static IEndpointRouteBuilder MapProjects(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Path, AddAsync);
        endpoints.MapGet(ProjectPath, FindAsync);
        return endpoints;
    }

    private static async Task<Results<Created<ProjectResponse>, ValidationProblem>> AddAsync(
        AddProjectRequest request, IProjectsApi projects, HttpRequest http, CancellationToken cancellation)
    {
        var result = await projects.AddAsync(request.Name, cancellation);

        return result.Value is { } project
            ? TypedResults.Created(Location(http.Path, project.Id), Describe(project))
            : TypedResults.ValidationProblem(Problem(result.Refusal, projects.MaxNameLength));
    }

    private static async Task<Results<Ok<ProjectResponse>, NotFound>> FindAsync(
        Guid id, IProjectsApi projects, CancellationToken cancellation)
    {
        var project = await projects.FindAsync(new ProjectId(id), cancellation);

        return project is null ? TypedResults.NotFound() : TypedResults.Ok(Describe(project));
    }

    /// <summary>Relative to the request, so it also resolves behind a proxy that adds a path prefix.</summary>
    private static string Location(PathString requested, ProjectId id) =>
        requested.Value!.EndsWith('/') ? $"{id.Value}" : $"{Path[1..]}/{id.Value}";

    private static ProjectResponse Describe(ProjectDetails project) => new(project.Id.Value, project.Name);

    private static Dictionary<string, string[]> Problem(AddProjectRefusal? refusal, int longestName) => refusal switch
    {
        AddProjectRefusal.NameNotAllowed => new(StringComparer.Ordinal)
        {
            [NameField] = [$"Give the project a name of 1 to {longestName} characters, without a NUL character."],
        },
        _ => throw new InvalidOperationException($"No message for the refusal '{refusal}'."),
    };
}
