using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Runs;
using OpenSDLC.Modules.Execution.Contracts.Threads;

namespace OpenSDLC.Modules.Execution.Domain.ValueObjects;

/// <summary>A person's message with an allowed text. With a question it is the answer, without one it is a note.</summary>
internal sealed record HumanMessage(MessageId Id, StageRunId Stage, QuestionId? Question, HumanText Text);
