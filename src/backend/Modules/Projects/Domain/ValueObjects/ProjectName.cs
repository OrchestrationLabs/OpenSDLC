namespace OpenSDLC.Modules.Projects.Domain.ValueObjects;

/// <summary>A project name: trimmed, not empty, without a NUL and at most <see cref="MaxLength"/> characters.</summary>
internal sealed record ProjectName
{
    public const int MaxLength = 200;

    /// <summary>PostgreSQL text cannot hold this character.</summary>
    private const char Nul = '\0';

    private ProjectName(string value) => Value = value;

    public string Value { get; }

    /// <summary>Returns the name, or null when the text is not allowed.</summary>
    public static ProjectName? From(string? text)
    {
        var trimmed = text?.Trim();

        return string.IsNullOrEmpty(trimmed) || trimmed.Length > MaxLength || trimmed.Contains(Nul)
            ? null
            : new ProjectName(trimmed);
    }
}
