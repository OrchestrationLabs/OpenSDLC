namespace OpenSDLC.ArchitectureTests.Support;

/// <summary>The hand-written C# files of the repository.</summary>
internal static class SourceFiles
{
    private const string RootMarker = "Directory.Packages.props";

    private static readonly string[] SourceFolders = [Path.Combine("src", "backend"), "tests"];

    private static readonly string[] BuildFolders = ["bin", "obj"];

    public static string RepositoryRoot { get; } = FindRoot(new DirectoryInfo(AppContext.BaseDirectory));

    public static IReadOnlyList<string> CSharp() =>
    [
        .. SourceFolders
            .Select(folder => Path.Combine(RepositoryRoot, folder))
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
            .Select(path => Path.GetRelativePath(RepositoryRoot, path))
            .Where(path => !path.Split(Path.DirectorySeparatorChar).Intersect(BuildFolders).Any())
            .Order(StringComparer.Ordinal),
    ];

    private static string FindRoot(DirectoryInfo? folder)
    {
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, RootMarker)))
        {
            folder = folder.Parent;
        }

        return folder?.FullName
            ?? throw new InvalidOperationException($"No folder above the tests holds {RootMarker}.");
    }
}
