using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.DeliverAnswer;

/// <summary>A sent message and the agent attempt that waits for it.</summary>
internal sealed record AnswerDelivery(SendMessageResult Result, OperationId Operation);
