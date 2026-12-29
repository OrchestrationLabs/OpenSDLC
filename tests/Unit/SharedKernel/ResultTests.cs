using OpenSDLC.SharedKernel;

namespace OpenSDLC.UnitTests.SharedKernel;

public sealed class ResultTests
{
    [Fact]
    public void AValueIsNotRefused()
    {
        Result<string, DayOfWeek> result = "done";

        Assert.Equal("done", result.Value);
        Assert.Null(result.Refusal);
    }

    [Fact]
    public void ARefusalHasNoValue()
    {
        Result<string, DayOfWeek> result = default(DayOfWeek);

        Assert.Equal(default(DayOfWeek), result.Refusal);
        Assert.Null(result.Value);
    }

    [Fact]
    public void AMissingValueIsAProgrammingError() =>
        Assert.Throws<ArgumentNullException>(() => (Result<string, DayOfWeek>)(string)null!);
}
