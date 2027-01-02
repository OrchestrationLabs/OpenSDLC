using System.Diagnostics;
using System.Globalization;

namespace OpenSDLC.Trials.WorkspaceIsolation.Support;

/// <summary>A process as the host sees it in /proc, also when it runs in a sandbox.</summary>
internal sealed record HostProcess(int Id, string Command)
{
    private const char Zombie = 'Z';
    private const char Stopped = 'T';

    /// <summary>Where /proc lists the processor time, counted from the field after the program name.</summary>
    private const int UserTime = 11;
    private const int SystemTime = 12;

    /// <summary>True while the process exists. A dead process that nobody collected does not count.</summary>
    public bool IsAlive => State() is not (null or Zombie);

    /// <summary>True while the kernel holds the process still.</summary>
    public bool IsFrozen => State() is Stopped;

    /// <summary>The processor time used so far, in clock ticks.</summary>
    public long ProcessorTicks => Fields() is { } fields
        ? long.Parse(fields[UserTime], CultureInfo.InvariantCulture) + long.Parse(fields[SystemTime], CultureInfo.InvariantCulture)
        : 0;

    /// <summary>Ends the process at once, as a crash would. Its children stay.</summary>
    public void Crash()
    {
        using var process = Process.GetProcessById(Id);
        process.Kill();
    }

    private char? State() => Fields()?[0][0];

    /// <summary>Reads the fields that follow the program name. Returns null when the process is gone.</summary>
    private string[]? Fields()
    {
        try
        {
            var stat = File.ReadAllText($"/proc/{Id}/stat");
            return stat[(stat.LastIndexOf(')') + 2)..].Split(' ');
        }
        catch (IOException)
        {
            return null;
        }
    }
}
