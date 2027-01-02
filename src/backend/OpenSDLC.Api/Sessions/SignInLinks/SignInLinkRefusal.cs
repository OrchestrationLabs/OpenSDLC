namespace OpenSDLC.Api.Sessions.SignInLinks;

/// <summary>Why there is no code for a sign-in link.</summary>
internal enum SignInLinkRefusal
{
    NoAnswer,

    WrongSecret,

    TooManyAttempts,

    /// <summary>Something answers at the address, but not the way the API does.</summary>
    NotTheApi,
}
