using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OpenSDLC.IntegrationTests.Support;

namespace OpenSDLC.IntegrationTests.Api.Contracts;

/// <summary>
/// Fails when an HTTP contract differs from the committed snapshot. Check the UI types for each
/// changed line, then copy the file this test names over <c>http-contracts.txt</c>.
/// </summary>
public sealed class HttpContractSnapshotTests(ApiFixture api)
{
    private const string SnapshotFile = "Api/Contracts/http-contracts.txt";

    private const string ActualFile = "http-contracts.actual.txt";

    [Fact]
    public async Task EveryHttpContractMatchesTheCommittedSnapshot()
    {
        var cancellation = TestContext.Current.CancellationToken;
        await using var host = api.StartApi();
        var actual = HttpContracts.Describe(host.Services.GetRequiredService<EndpointDataSource>());
        var actualPath = Path.Combine(AppContext.BaseDirectory, ActualFile);
        await File.WriteAllTextAsync(actualPath, actual, cancellation);

        var snapshot = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, SnapshotFile), cancellation);

        Assert.True(
            string.Equals(snapshot.ReplaceLineEndings("\n"), actual, StringComparison.Ordinal),
            $"The HTTP contracts changed. Compare {actualPath} with tests/Integration/{SnapshotFile}.\n\n{actual}");
    }
}
