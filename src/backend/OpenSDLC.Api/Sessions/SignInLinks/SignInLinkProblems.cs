using System.Diagnostics;

namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>Tells the operator why there is no sign-in link and what to do. No text holds the secret.</summary>
internal static class SignInLinkProblems
{
    public static string NoSecretFile(string path) =>
        $"There is no secret file at {path}. Start the API once, because it creates the file.";

    public static string NoLocalAddress(string program, string? address, string option) => address is null
        ? $"No setting holds the address of the {program}. Run this command from the folder of the API, or add --{option}."
        : $"{address} is no address on this computer. Name the address of the {program} with --{option}.";

    public static string NoCode(SignInLinkRefusal refusal, Uri api, string secretFile) => refusal switch
    {
        SignInLinkRefusal.NoAnswer => $"The API does not answer at {api}. Start it, then run this command again.",
        SignInLinkRefusal.WrongSecret =>
            $"The API at {api} does not accept the secret in {secretFile}. Restart the API if the file is new.",
        SignInLinkRefusal.TooManyAttempts => "Too many sign-in attempts. Wait a minute, then try again.",
        SignInLinkRefusal.NotTheApi => $"The program at {api} does not answer like the API of OpenSDLC. Check the address.",
        _ => throw new UnreachableException($"No words for the refusal '{refusal}'."),
    };
}
