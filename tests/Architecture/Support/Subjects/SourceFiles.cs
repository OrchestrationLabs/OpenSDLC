namespace OpenSDLC.ArchitectureTests.Support.Subjects;

/// <summary>The hand-written C# files of the repository.</summary>
internal static class SourceFiles
{
    private const string RootMarker = "Directory.Packages.props";

    private static readonly string ProductionFolder = Path.Combine("src", "backend");

    private static readonly string[] SourceFolders = [ProductionFolder, "tests"];

    private static readonly string[] BuildFolders = ["bin", "obj"];

    private static readonly string ModulesFolder = Path.Combine("src", "backend", "Modules");

    private static readonly string IntegrationsFolder = Path.Combine("src", "backend", "Integrations");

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

    /// <summary>Returns the source text of the same files by path, without the tests.</summary>
    public static async Task<IReadOnlyDictionary<string, string>> ReadProductionCSharpAsync(CancellationToken cancellation)
    {
        var files = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var file in CSharp().Where(file => file.StartsWith(ProductionFolder, StringComparison.Ordinal)))
        {
            files[file] = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot, file), cancellation);
        }

        return files;
    }

    /// <summary>The name of every project under the modules folder, whether the host references it or not.</summary>
    public static IReadOnlyList<string> ModuleProjectNames() => ProjectNames(ModulesFolder);

    /// <summary>The name of every project under the integrations folder.</summary>
    public static IReadOnlyList<string> IntegrationProjectNames() => ProjectNames(IntegrationsFolder);

    private static IReadOnlyList<string> ProjectNames(string folder) =>
    [
        .. Directory
            .EnumerateFiles(Path.Combine(RepositoryRoot, folder), "*.csproj", SearchOption.AllDirectories)
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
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
