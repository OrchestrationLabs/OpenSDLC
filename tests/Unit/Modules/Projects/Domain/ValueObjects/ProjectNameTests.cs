using OpenSDLC.Modules.Projects.Domain.ValueObjects;

namespace OpenSDLC.UnitTests.Modules.Projects.Domain.ValueObjects;

public sealed class ProjectNameTests
{
    private const int LongestAllowed = 200;

    [Theory]
    [InlineData("Billing", "Billing")]
    [InlineData("  Billing service  ", "Billing service")]
    [InlineData("x", "x")]
    public void AnAllowedNameIsKeptWithoutOuterSpaces(string text, string expected) =>
        Assert.Equal(expected, ProjectName.From(text)?.Value);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    [InlineData("Bill\0ing")]
    public void AMissingOrUnstorableNameIsRefused(string? text) => Assert.Null(ProjectName.From(text));

    [Theory]
    [InlineData(LongestAllowed, true)]
    [InlineData(LongestAllowed + 1, false)]
    public void ANameIsAllowedUpToTheLongestLength(int length, bool allowed) =>
        Assert.Equal(allowed, ProjectName.From(new string('n', length)) is not null);

    [Fact]
    public void TheLongestLengthIsTwoHundredCharacters() =>
        Assert.Equal(LongestAllowed, ProjectName.MaxLength);
}
