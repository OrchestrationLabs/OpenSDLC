using OpenSDLC.Api.Sessions.Requests;

namespace OpenSDLC.Api.Sessions;

/// <summary>Decides whether a sign-in may open a session. It spends the code of a link.</summary>
internal sealed class SignInCheck(OperatorSecret secret, SignInCodeStore codes)
{
    public const string WrongSecret = "This is not the secret of this installation.";

    private const string DeadLink =
        "This sign-in link does not work any more. It was used, has expired or was replaced by a newer one. "
        + "Create a new link, or paste the secret.";

    /// <summary>Returns why the sign-in is refused, or nothing.</summary>
    public string? FindRefusal(SignInRequest request)
    {
        if (request.Code is { } code)
        {
            return codes.TryUse(code) ? null : DeadLink;
        }

        return secret.Matches(request.Secret) ? null : WrongSecret;
    }
}
