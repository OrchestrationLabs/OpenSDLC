namespace OpenSDLC.ArchitectureTests.Support.Rules;

internal static class Violations
{
    /// <summary>Fails with every violation on its own line, so none is cut from the test output.</summary>
    public static void AssertNone(IReadOnlyCollection<string> violations)
    {
        if (violations.Count > 0)
        {
            Assert.Fail(string.Join(Environment.NewLine, violations));
        }
    }
}
