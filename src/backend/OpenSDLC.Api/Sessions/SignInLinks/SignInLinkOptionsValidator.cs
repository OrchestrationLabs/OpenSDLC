using Microsoft.Extensions.Options;

namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>Accepts only web addresses on this computer, so the secret and the code stay on it.</summary>
internal sealed class SignInLinkOptionsValidator : IValidateOptions<SignInLinkOptions>
{
    public ValidateOptionsResult Validate(string? name, SignInLinkOptions options)
    {
        if (!IsLocal(options.CalledAddress))
        {
            return ValidateOptionsResult.Fail(
                SignInLinkProblems.NoLocalAddress("API", options.CalledAddress, WebHostDefaults.ServerUrlsKey));
        }

        return IsLocal(options.PageAddress)
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(
                SignInLinkProblems.NoLocalAddress("UI", options.PageAddress, nameof(SignInLinkOptions.PageAddress)));
    }

    private static bool IsLocal(string? address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var parsed)
        && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps)
        && parsed.IsLoopback;
}
