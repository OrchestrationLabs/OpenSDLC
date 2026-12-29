namespace OpenSDLC.Modules.Execution.Domain.ValueObjects;

/// <summary>Text a person wrote: trimmed, not empty, without a NUL and at most <see cref="MaxLength"/> characters.</summary>
internal sealed record HumanText
{
    public const int MaxLength = 4000;

    private const char Nul = '\0';

    private HumanText(string value) => Value = value;

    public string Value { get; }

    /// <summary>Returns the text, or null when it is not allowed.</summary>
    public static HumanText? From(string? text)
    {
        var trimmed = text?.Trim();

        return string.IsNullOrEmpty(trimmed) || trimmed.Length > MaxLength || trimmed.Contains(Nul)
            ? null
            : new HumanText(trimmed);
    }
}
