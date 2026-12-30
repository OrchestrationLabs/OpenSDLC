namespace OpenSDLC.IntegrationTests.Support.Clients;

/// <summary>What the sign-in link command left on the terminal.</summary>
internal sealed record SignInLinkOutput(int ExitCode, string Output, string Errors);
