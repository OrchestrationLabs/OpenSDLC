namespace OpenSDLC.Api.Sessions;

/// <summary>Where the secret of this installation is kept. The API and the sign-in link command share it.</summary>
internal sealed class OperatorSecretOptions
{
    private const string DefaultFolder = ".opensdlc";

    private const string DefaultFile = "operator-secret";

    public string OperatorSecretFile { get; init; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), DefaultFolder, DefaultFile);
}
