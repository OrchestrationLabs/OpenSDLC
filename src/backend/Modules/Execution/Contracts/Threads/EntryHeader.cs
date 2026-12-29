using OpenSDLC.Modules.Execution.Contracts.Runs;

namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>Where an entry stands in its run. The sequence starts at 1 and has no gaps.</summary>
public sealed record EntryHeader(int Sequence, DateTimeOffset Time, StageDetails Stage, bool IsSimulated);
