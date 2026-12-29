using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenSDLC.IntegrationTests.Support.Fixtures;
using OpenSDLC.IntegrationTests.Support.Snapshots;

namespace OpenSDLC.IntegrationTests.Api;

/// <summary>
/// Fails when an HTTP contract differs from the committed snapshot. Check the UI types for each
/// changed line, then copy the file this test names over <c>http-contracts.txt</c>.
/// </summary>
public sealed class HttpContractSnapshotTests(ApiFixture api)
{
    private const string SnapshotFile = "Api/http-contracts.txt";

    private const string ActualFile = "http-contracts.actual.txt";

    [Fact]
    public async Task EveryHttpContractMatchesTheCommittedSnapshot()
    {
        var cancellation = TestContext.Current.CancellationToken;
        await using var host = api.StartApi();
        var actual = HttpContractDescriber.Describe(
            host.Services.GetRequiredService<EndpointDataSource>(),
            host.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions);
        var actualPath = Path.Combine(AppContext.BaseDirectory, ActualFile);
        await File.WriteAllTextAsync(actualPath, actual, cancellation);

        var snapshot = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, SnapshotFile), cancellation);

        Assert.True(
            string.Equals(snapshot.ReplaceLineEndings("\n"), actual, StringComparison.Ordinal),
            $"The HTTP contracts changed. Compare {actualPath} with tests/Integration/{SnapshotFile}.\n\n{actual}");
    }

    [Fact]
    public void TheSnapshotFollowsHowEachFieldIsSerialized() =>
        Assert.Equal(
            "SampleThread { id: guid, sent_by: string?, parts: SamplePart { text: string }?[], tags: string?[], "
            + "labels: map<int?>, state: \"Open\"|\"done\", required title: string, replies: SampleThread[]?, note?: string? }",
            new JsonShapeDescriber(JsonSerializerOptions.Web).Describe(typeof(SampleThread)));
}
