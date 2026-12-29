namespace OpenSDLC.Modules.Execution.Contracts.Messages;

/// <summary>Identifies a person's message. The caller chooses it, so a repeated send is stored once.</summary>
public readonly record struct MessageId(Guid Value);
