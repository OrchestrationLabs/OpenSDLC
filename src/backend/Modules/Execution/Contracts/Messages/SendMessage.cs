using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Modules.Execution.Contracts.Messages;

/// <summary>A person's message to a stage. With a question it is the answer, without one it is a note.</summary>
public sealed record SendMessage(RunId Run, StageRunId Stage, MessageId Id, QuestionId? Question, string? Text);
