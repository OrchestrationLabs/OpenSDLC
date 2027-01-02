using OpenSDLC.ArchitectureTests.Support.Rules;
using OpenSDLC.ArchitectureTests.Support.Subjects;

namespace OpenSDLC.ArchitectureTests.CodeRules;

public sealed class SettingReadTests
{
    private const string AnyFile = "Any.cs";

    [Fact]
    public async Task OnlyStartupCodeHandlesAllSettings()
    {
        var files = await SourceFiles.ReadProductionCSharpAsync(TestContext.Current.CancellationToken);

        Assert.NotEmpty(files);
        Violations.AssertNone(SettingReads.In(files));
    }

    [Theory]
    [InlineData("class Any(IConfiguration settings);", "IConfiguration")]
    [InlineData("class Any { void Use(IConfigurationSection section) { } }", "IConfigurationSection")]
    [InlineData("class Any { object Use(IServiceProvider all) => all.GetRequiredService<IConfiguration>(); }", "IConfiguration")]
    [InlineData("class Any { object Use(WebApplication app) => app.Configuration; }", "Configuration")]
    [InlineData("class Any { object? Use() => Environment.GetEnvironmentVariable(string.Empty); }", "GetEnvironmentVariable")]
    public void AReadOfAllSettingsIsReported(string source, string name) =>
        Assert.Contains($"{AnyFile}: {name}", ReadsIn(AnyFile, source));

    [Theory]
    [InlineData("class Any(Microsoft.Extensions.Options.IOptions<object> options) { object Use() => options.Value; }")]
    [InlineData("class Any { void Use(IServiceCollection all) => all.AddOptions<object>().BindConfiguration(string.Empty); }")]
    public void TypedOptionsAreAllowed(string source) =>
        Assert.Empty(ReadsIn(AnyFile, source));

    [Theory]
    [InlineData("src/backend/OpenSDLC.Api/Program.cs", true)]
    [InlineData("src/backend/OpenSDLC.ServiceDefaults/ServiceTelemetry.cs", true)]
    [InlineData("src/backend/OpenSDLC.Api/Sessions/SessionSetup.cs", false)]
    public void OnlyTheStartupFilesMayHandleThem(string file, bool allowed) => Assert.Equal(
        allowed,
        ReadsIn(file.Replace('/', Path.DirectorySeparatorChar), "class Any(IConfiguration settings);").Count == 0);

    private static IReadOnlyList<string> ReadsIn(string file, string source) =>
        SettingReads.In(new Dictionary<string, string>(StringComparer.Ordinal) { [file] = source });
}
