using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Modules.Execution.Domain.ValueObjects;

public sealed class HumanTextTests
{
    [Theory]
    [InlineData("Use PostgreSQL", "Use PostgreSQL")]
    [InlineData("  two\nlines ", "two\nlines")]
    public void AllowedTextIsTrimmed(string text, string expected) =>
        Assert.Equal(expected, HumanText.From(text)?.Value);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \n ")]
    [InlineData("a\0b")]
    public void MissingTextAndANulAreRefused(string? text) => Assert.Null(HumanText.From(text));

    [Theory]
    [InlineData(HumanText.MaxLength, true)]
    [InlineData(HumanText.MaxLength + 1, false)]
    public void TextIsAllowedUpToTheLimit(int length, bool allowed) =>
        Assert.Equal(allowed, HumanText.From(new string('a', length)) is not null);
}
