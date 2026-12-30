using System.Diagnostics;
using System.Globalization;

namespace OpenSDLC.Trials.AgentRuntime.Support;

/// <summary>A process that the agent's shell command started. The command writes its ID to a file.</summary>
internal static class AgentProcess
{
    /// <summary>Waits for the file and returns the ID in it.</summary>
    public static async Task<int> ReadIdAsync(string file)
    {
        var id = 0;
        await Wait.UntilAsync($"{Path.GetFileName(file)} holds a process ID", () => TryReadId(file, out id));
        return id;
    }

    /// <summary>True while the process runs. A dead process that nobody collected does not count.</summary>
    public static bool IsRunning(int id)
    {
        try
        {
            var stat = File.ReadAllText($"/proc/{id}/stat");
            return stat[(stat.LastIndexOf(')') + 2)] != 'Z';
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Ends whatever a probe left behind.</summary>
    public static void EndAll(string folder)
    {
        foreach (var file in Directory.EnumerateFiles(folder, "*.pid"))
        {
            if (TryReadId(file, out var id) && IsRunning(id))
            {
                using var process = Process.GetProcessById(id);
                process.Kill();
            }
        }
    }

    private static bool TryReadId(string file, out int id)
    {
        id = 0;
        return File.Exists(file)
            && int.TryParse(File.ReadAllText(file), NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out id);
    }
}
