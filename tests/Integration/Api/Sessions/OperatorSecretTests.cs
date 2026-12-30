using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenSDLC.IntegrationTests.Support.Clients;
using OpenSDLC.IntegrationTests.Support.Files;
using OpenSDLC.IntegrationTests.Support.Fixtures;

namespace OpenSDLC.IntegrationTests.Api.Sessions;

/// <summary>Each test starts with an empty folder in place of the user folder.</summary>
public sealed class OperatorSecretTests(ApiFixture api) : IDisposable
{
    private readonly DirectoryInfo _userFolder = Directory.CreateTempSubdirectory("opensdlc-user-");

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private string SecretFile => Path.Combine(_userFolder.FullName, ".opensdlc", "operator-secret");

    [Fact]
    public async Task TheFirstStartCreatesASecretThatALaterStartKeeps()
    {
        await using (var first = Start())
        {
            using var client = first.CreatePageClient();
        }

        var secret = await File.ReadAllTextAsync(SecretFile, Token);
        await using var second = Start();
        using var page = second.CreatePageClient();
        using var signedIn = await page.SignInAsync(secret);

        Assert.Matches("^[0-9a-f]{64}$", secret.Trim());
        Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
        Assert.Equal(secret, await File.ReadAllTextAsync(SecretFile, Token));
    }

    [Fact]
    public async Task OnlyTheCurrentUserCanReadTheSecret()
    {
        if (OperatingSystem.IsWindows())
        {
            Assert.Skip("On Windows the folder decides who may open the file.");
            return;
        }

        await using var host = Start();
        using var client = host.CreatePageClient();

        Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(SecretFile));
        Assert.Equal(
            UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute,
            File.GetUnixFileMode(Path.GetDirectoryName(SecretFile)!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("too short")]
    public async Task AnIncompleteSecretStopsTheStart(string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SecretFile)!);
        await OwnerFile.WriteAsync(SecretFile, content);
        await using var host = Start();

        Assert.Equal(
            $"{SecretFile} holds no complete secret. Delete it and start again.",
            Assert.Throws<InvalidOperationException>(host.CreateClient).Message);
    }

    [Theory]
    [InlineData(UnixFileMode.GroupRead)]
    [InlineData(UnixFileMode.OtherRead)]
    [InlineData(UnixFileMode.OtherWrite)]
    public async Task ASecretThatOtherUsersMayOpenStopsTheStart(UnixFileMode opened)
    {
        if (OperatingSystem.IsWindows())
        {
            Assert.Skip("On Windows the folder decides who may open the file.");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(SecretFile)!);
        await OwnerFile.WriteAsync(SecretFile, ApiFixture.Secret);
        File.SetUnixFileMode(SecretFile, File.GetUnixFileMode(SecretFile) | opened);
        await using var host = Start();

        Assert.StartsWith(
            $"Other users may open {SecretFile}.",
            Assert.Throws<InvalidOperationException>(host.CreateClient).Message,
            StringComparison.Ordinal);
    }

    public void Dispose() => _userFolder.Delete(recursive: true);

    private WebApplicationFactory<Program> Start() =>
        api.StartApi().WithWebHostBuilder(builder => builder.UseSetting(ApiFixture.SecretFileSetting, SecretFile));
}
