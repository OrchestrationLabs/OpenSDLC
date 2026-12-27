using OpenSDLC.Modules.Projects.Contracts;

namespace OpenSDLC.Modules.Projects.Domain;

/// <summary>A project name: trimmed, not empty and at most <see cref="MaxLength"/> characters.</summary>
internal sealed record ProjectName
{
    public const int MaxLength = ProjectLimits.MaxNameLength;

    private ProjectName(string value) => Value = value;

    public string Value { get; }

    /// <summary>Returns the name, or null when the text is not allowed.</summary>
    public static ProjectName? From(string? text)
    {
        var trimmed = text?.Trim();

        return string.IsNullOrEmpty(trimmed) || trimmed.Length > MaxLength ? null : new ProjectName(trimmed);
    }
}
