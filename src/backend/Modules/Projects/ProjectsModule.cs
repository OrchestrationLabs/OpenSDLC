using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.Modules.Projects.Application;
using OpenSDLC.Modules.Projects.Application.Ports;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Infrastructure.Persistence;

namespace OpenSDLC.Modules.Projects;

/// <summary>Registers the Projects module in the host. Only the host uses it.</summary>
public static class ProjectsModule
{
    /// <summary>Adds the module. The connection string is read when the database is first used.</summary>
    public static IServiceCollection AddProjectsModule(
        this IServiceCollection services,
        Func<IServiceProvider, string?> connectionString)
    {
        services.AddDbContext<ProjectsDbContext>(
            (provider, options) => ProjectsDbOptions.Configure(options, connectionString(provider)));
        services.AddScoped<IProjectStore, ProjectStore>();
        services.AddScoped<IProjectsApi, ProjectsApi>();
        return services;
    }

    /// <summary>Applies the pending migrations of the module's own schema.</summary>
    public static async Task MigrateProjectsAsync(this IServiceProvider services, CancellationToken cancellation)
    {
        await using var scope = services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ProjectsDbContext>().Database;
        await database.MigrateAsync(cancellation);
    }
}
