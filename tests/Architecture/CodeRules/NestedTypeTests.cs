using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.CodeRules;

public sealed class NestedTypeTests
{
    [Fact]
    public async Task NoSourceFileNestsAType()
    {
        var files = SourceFiles.CSharp();
        var nested = new List<string>();

        foreach (var file in files)
        {
            var path = Path.Combine(SourceFiles.RepositoryRoot, file);
            var source = await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken);
            nested.AddRange(NestedTypes.In(source).Select(type => $"{file}: {type}"));
        }

        Assert.NotEmpty(files);
        Violations.AssertNone(nested);
    }

    [Theory]
    [InlineData("class Outer { class Inner; }")]
    [InlineData("record Outer { enum Inner { None } }")]
    [InlineData("struct Outer { delegate void Inner(); }")]
    [InlineData("interface IOuter { interface Inner; }")]
    public void ANestedTypeIsReported(string source) =>
        Assert.Equal(["Inner"], NestedTypes.In(source));

    [Fact]
    public void AnExtensionBlockIsNotANestedType() =>
        Assert.Empty(NestedTypes.In("static class Outer { extension(string text) { } }"));
}
