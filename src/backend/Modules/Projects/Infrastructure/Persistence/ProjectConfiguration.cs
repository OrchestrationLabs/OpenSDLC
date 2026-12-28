using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenSDLC.Modules.Projects.Contracts;
using OpenSDLC.Modules.Projects.Domain.Entities;
using OpenSDLC.Modules.Projects.Domain.ValueObjects;

namespace OpenSDLC.Modules.Projects.Infrastructure.Persistence;

/// <summary>Maps a project to its table and converts its value objects.</summary>
internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable(ProjectsSchema.ProjectsTable);
        builder.HasKey(project => project.Id);
        builder.Property(project => project.Id)
            .HasConversion(id => id.Value, value => new ProjectId(value))
            .ValueGeneratedNever();
        builder.Property(project => project.Name)
            .HasConversion(name => name.Value, value => ProjectName.From(value)!)
            .HasMaxLength(ProjectName.MaxLength);
    }
}
