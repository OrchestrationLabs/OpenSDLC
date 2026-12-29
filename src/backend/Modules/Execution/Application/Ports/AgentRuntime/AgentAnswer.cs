using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Domain.ValueObjects;

namespace OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;

/// <summary>An operator's reply to one question of one attempt.</summary>
internal sealed record AgentAnswer(OperationId Operation, QuestionId Question, string Text);
