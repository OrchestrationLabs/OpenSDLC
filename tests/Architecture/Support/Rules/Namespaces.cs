namespace OpenSDLC.ArchitectureTests.Support.Rules;

internal static class Namespaces
{
    /// <summary>The namespace of the .NET base class library.</summary>
    public const string BaseClassLibrary = "System";

    public static bool IsWithin(string candidate, string root) =>
        candidate.Equals(root, StringComparison.Ordinal)
        || candidate.StartsWith($"{root}.", StringComparison.Ordinal);
}
