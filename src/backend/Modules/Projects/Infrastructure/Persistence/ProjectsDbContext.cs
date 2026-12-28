using Microsoft.EntityFrameworkCore;
using OpenSDLC.Modules.Projects.Domain.Entities;

namespace OpenSDLC.Modules.Projects.Infrastructure.Persistence;

/// <summary>The module's tables. Everything it maps lives in the <c>projects</c> schema.</summary>
internal sealed class ProjectsDbContext(DbContextOptions<ProjectsDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(ProjectsSchema.Name);
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
    }
}
