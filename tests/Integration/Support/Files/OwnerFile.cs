namespace OpenSDLC.IntegrationTests.Support.Files;

/// <summary>Writes a file that other users may not open, as the API requires of its secret.</summary>
internal static class OwnerFile
{
    public static async Task WriteAsync(string path, string text)
    {
        var options = new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write };

        if (!OperatingSystem.IsWindows())
        {
            options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        }

        await using var writer = new StreamWriter(path, options);
        await writer.WriteAsync(text);
    }
}
