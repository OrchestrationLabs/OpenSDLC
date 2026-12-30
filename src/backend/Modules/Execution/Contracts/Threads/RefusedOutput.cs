namespace OpenSDLC.Modules.Execution.Contracts.Threads;

/// <summary>Output that was refused, with the limit it broke. The output itself is not kept.</summary>
public sealed record RefusedOutput(AgentOutputRefusal Refusal, int MaxLength);
