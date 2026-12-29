using OpenSDLC.Modules.Execution.Application.Ports.AgentRuntime;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.SharedKernel;

namespace OpenSDLC.Modules.Execution.Application.ReceiveMessage;

/// <summary>What became of a message, and the answer that the agent still has to receive.</summary>
internal sealed record ReceivedMessage(Result<ThreadEntry, SendMessageRefusal> Result, AgentAnswer? Undelivered);
