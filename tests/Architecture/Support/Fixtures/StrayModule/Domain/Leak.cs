using Microsoft.Extensions.Logging;

namespace Stray;

/// <summary>
/// Deliberate violation. Its namespace is outside the module, so the rules that find
/// a module by namespace miss both the public type and its framework reference.
/// </summary>
public sealed class Leak(ILogger logger)
{
    public ILogger Logger { get; } = logger;
}
