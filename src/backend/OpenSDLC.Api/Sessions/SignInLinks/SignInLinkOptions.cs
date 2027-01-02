namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>The addresses that a sign-in link needs.</summary>
internal sealed class SignInLinkOptions
{
    /// <summary>The addresses the API listens on, from <c>--urls</c>.</summary>
    public string? Urls { get; init; }

    /// <summary>The address of the API when <see cref="Urls"/> names none.</summary>
    public string? ApiAddress { get; init; }

    public string? PageAddress { get; init; }

    /// <summary>The address the command asks for a code.</summary>
    public string? CalledAddress => Urls?.Split(';')[0] ?? ApiAddress;
}
