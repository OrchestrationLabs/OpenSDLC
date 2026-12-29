using OpenSDLC.Modules.Execution.Application.ReceiveMessage;
using OpenSDLC.Modules.Execution.Contracts.Messages;
using OpenSDLC.Modules.Execution.Contracts.Threads;
using OpenSDLC.Modules.Execution.Infrastructure.Memory;
using OpenSDLC.UnitTests.Support.Builders;
using OpenSDLC.UnitTests.Support.Fakes;

namespace OpenSDLC.UnitTests.Modules.Execution.Application.ReceiveMessage;

public sealed class MessageReceiverTests
{
    private static readonly QuestionId Question = new(Guid.NewGuid());

    private readonly InMemoryRunStore _runs = new();
    private readonly FakeAgentRuntime _agent = new();
    private readonly MessageReceiver _receiver;

    public MessageReceiverTests() => _receiver = new MessageReceiver(_runs, _agent, TimeProvider.System);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ARepeatedAnswerReachesTheAgentOnce()
    {
        var answer = await AnswerToARunThatAskedAsync();

        var first = await _receiver.ReceiveAsync(answer, Token);
        var repeated = await _receiver.ReceiveAsync(answer, Token);

        Assert.Same(first.Value, repeated.Value);
        Assert.Equal(answer.Text, Assert.Single(_agent.Answers).Text);
    }

    [Fact]
    public async Task ARetryDeliversAnAnswerThatDidNotReachTheAgent()
    {
        var answer = await AnswerToARunThatAskedAsync();
        _agent.FailsNextAnswer = true;
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => _receiver.ReceiveAsync(answer, Token));

        await _receiver.ReceiveAsync(answer, Token);

        Assert.Equal(Question, Assert.Single(_agent.Answers).Question);
        Assert.Contains(nameof(HttpRequestException), failure.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(FakeAgentRuntime.FailureText, failure.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ANoteDoesNotReachTheAgent()
    {
        var answer = await AnswerToARunThatAskedAsync();

        await _receiver.ReceiveAsync(answer with { Question = null }, Token);

        Assert.Empty(_agent.Answers);
    }

    private async Task<SendMessage> AnswerToARunThatAskedAsync()
    {
        var run = RunBuilder.Build();
        run.Ask(Question, "May I add Redis?", DateTimeOffset.UnixEpoch, isSimulated: true);
        await _runs.AddAsync(run, Token);

        return new SendMessage(run.Id, run.Stage.Id, new MessageId(Guid.NewGuid()), Question, "Use PostgreSQL");
    }
}
