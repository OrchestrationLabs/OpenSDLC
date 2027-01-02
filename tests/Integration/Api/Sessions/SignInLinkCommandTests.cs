using System.Net;
using System.Text.RegularExpressions;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Fakes;
using OpenSDLC.IntegrationTests.Support.Files;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Sessions;

/// <summary>Runs the command against an API that listens on a real port of this computer.</summary>
public sealed partial class SignInLinkCommandTests(ApiFixture api) : IDisposable
{
    /// <summary>Nothing listens on this reserved port.</summary>
    private const string NoApi = "http://localhost:1";

    private const string ApiOption = "--urls";

    private const string PageOption = "--PageAddress";

    private const string LinkReply = """{"code":"abc"}""";

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("opensdlc-link-");

    private string SecretFile => Path.Combine(_folder.FullName, "operator-secret");

    [Fact]
    public async Task ItPrintsALinkThatSignsInAndDoesNotHoldTheSecret()
    {
        await OwnerFile.WriteAsync(SecretFile, ApiFixture.Secret);
        await using var host = api.StartApi();
        host.UseKestrel(0);
        host.StartServer();
        var address = host.ClientOptions.BaseAddress.GetLeftPart(UriPartial.Authority);

        var result = await SignInLinkProcess.RunAsync(SecretFile, ApiOption, address);

        Assert.Equal((0, string.Empty), (result.ExitCode, result.Errors));
        var link = LinkPattern().Match(result.Output);
        Assert.True(link.Success, result.Output);
        Assert.DoesNotContain(ApiFixture.Secret, result.Output, StringComparison.Ordinal);
        using var page = host.CreateClient();
        page.DefaultRequestHeaders.Add(OperatorClients.OriginHeader, address);
        using var signedIn = await page.SignInWithCodeAsync(link.Groups["code"].Value);
        Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
    }

    [Theory]
    [InlineData(null, NoApi, "There is no secret file at ")]
    [InlineData("too short", NoApi, "holds no complete secret")]
    [InlineData(ApiFixture.Secret, NoApi, "The API does not answer at http://localhost:1/. Start it")]
    [InlineData(ApiFixture.Secret, "http://api.example:5000", "is no address on this computer")]
    public async Task ItSaysWhyThereIsNoLink(string? secret, string address, string expected)
    {
        if (secret is not null)
        {
            await OwnerFile.WriteAsync(SecretFile, secret);
        }

        var result = await SignInLinkProcess.RunAsync(SecretFile, ApiOption, address);

        Assert.Equal((1, string.Empty), (result.ExitCode, result.Output));
        Assert.Contains(expected, result.Errors, StringComparison.Ordinal);
        Assert.DoesNotContain(ApiFixture.Secret, result.Errors, StringComparison.Ordinal);
        Assert.Equal(secret is not null, File.Exists(SecretFile));
    }

    [Theory]
    [InlineData("https://ui.example")]
    [InlineData("http://localhost:5173@ui.example")]
    [InlineData("file:///sign-in.html")]
    [InlineData("localhost")]
    public async Task ItPrintsNoLinkToAnotherComputer(string pageAddress)
    {
        await OwnerFile.WriteAsync(SecretFile, ApiFixture.Secret);
        await using var program = await FakeLinkApi.StartAsync(LinkReply);

        var result = await SignInLinkProcess.RunAsync(SecretFile, ApiOption, program.Address, PageOption, pageAddress);

        Assert.Equal((1, string.Empty), (result.ExitCode, result.Output));
        Assert.StartsWith($"{pageAddress} is no address on this computer.", result.Errors, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("http://localhost:4173")]
    [InlineData("https://127.0.0.1:8443/")]
    public async Task ItPrintsALinkToAnotherAddressOfThisComputer(string pageAddress)
    {
        await OwnerFile.WriteAsync(SecretFile, ApiFixture.Secret);
        await using var program = await FakeLinkApi.StartAsync(LinkReply);

        var result = await SignInLinkProcess.RunAsync(SecretFile, ApiOption, program.Address, PageOption, pageAddress);

        Assert.Equal((0, $"{pageAddress.TrimEnd('/')}/#sign-in-code=abc"), (result.ExitCode, result.Output));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""{"code":""}""")]
    [InlineData("<html></html>")]
    public async Task AReplyWithoutACodeIsExplained(string reply)
    {
        await OwnerFile.WriteAsync(SecretFile, ApiFixture.Secret);
        await using var program = await FakeLinkApi.StartAsync(reply);

        var result = await SignInLinkProcess.RunAsync(SecretFile, ApiOption, program.Address);

        Assert.Equal((1, string.Empty), (result.ExitCode, result.Output));
        Assert.Contains("does not answer like the API of OpenSDLC", result.Errors, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("No setting holds the address of the API.")]
    [InlineData("No setting holds the address of the UI.", ApiOption, NoApi)]
    public async Task WithoutASettingsFileItNamesTheMissingAddress(string expected, params string[] options)
    {
        await OwnerFile.WriteAsync(SecretFile, ApiFixture.Secret);

        var result = await SignInLinkProcess.RunInAsync(_folder.FullName, SecretFile, options);

        Assert.Equal((1, string.Empty), (result.ExitCode, result.Output));
        Assert.StartsWith(expected, result.Errors, StringComparison.Ordinal);
    }

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>The link that the UI understands. Its code sits after the #.</summary>
    [GeneratedRegex("^http://localhost:5173/#sign-in-code=(?<code>[0-9a-f]{64})$")]
    private static partial Regex LinkPattern();
}
