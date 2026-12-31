using OpenSDLC.Trials.WorkspaceIsolation.Support.OpenShell;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>A folder on the host for files that leave a sandbox. A file enters only without the secret.</summary>
internal sealed class Evidence(string folder, string secret)
{
    public const string Mask = "[secret removed]";

    public string PathOf(string name) => Path.Combine(folder, name);

    /// <summary>Downloads one file. Returns false and keeps nothing when it is a link, is refused or holds the secret.</summary>
    public async Task<bool> TrySaveAsync(Sandbox sandbox, string source)
    {
        var arrivals = Directory.CreateTempSubdirectory("opensdlc-arrival-");

        try
        {
            var download = await sandbox.DownloadAsync(source, arrivals.FullName);
            var files = arrivals.GetFileSystemInfos();

            if (!download.Succeeded || files is not [FileInfo { LinkTarget: null } file] || HoldsSecret(await File.ReadAllTextAsync(file.FullName)))
            {
                return false;
            }

            Directory.CreateDirectory(folder);
            file.CopyTo(PathOf(file.Name), overwrite: true);
            return true;
        }
        finally
        {
            arrivals.Delete(recursive: true);
        }
    }

    /// <summary>Replaces the secret in a line of live output.</summary>
    public string Screen(string line) => line.Replace(secret, Mask, StringComparison.Ordinal);

    private bool HoldsSecret(string text) => text.Contains(secret, StringComparison.Ordinal);
}
