using System.Text.Json;

namespace OpenSDLC.Trials.AgentRuntime.Support.FakeModel;

/// <summary>Writes a reply in the streaming format of the OpenAI chat completions protocol.</summary>
internal sealed class ModelStream(HttpContext context)
{
    private const string ContentType = "text/event-stream";

    public async Task WriteAsync(ModelReply reply)
    {
        if (reply.Status != StatusCodes.Status200OK)
        {
            await RefuseAsync(reply);
            return;
        }

        context.Response.ContentType = ContentType;
        await context.Response.StartAsync(context.RequestAborted);
        await WriteContentAsync(reply);

        if (reply.End == ReplyEnding.Cut)
        {
            context.Abort();
        }

        if (reply.End == ReplyEnding.Complete)
        {
            await WriteEndAsync(reply);
        }
    }

    private async Task RefuseAsync(ModelReply reply)
    {
        context.Response.StatusCode = reply.Status;

        if (reply.RetryAfter is { } wait)
        {
            context.Response.Headers["retry-after-ms"] = $"{wait.TotalMilliseconds}";
        }

        await context.Response.WriteAsJsonAsync(new { error = new { message = "Synthetic refusal" } }, context.RequestAborted);
    }

    private async Task WriteEndAsync(ModelReply reply)
    {
        reply.Ending?.TrySetResult();
        await SendAsync(Chunk(new { }, reply.Tool is null ? "stop" : "tool_calls"));
        await WriteUsageAsync(reply.Usage);
        await context.Response.WriteAsync("data: [DONE]\n\n", context.RequestAborted);
    }

    private async Task WriteContentAsync(ModelReply reply)
    {
        foreach (var word in reply.Words)
        {
            await SendAsync(Chunk(new { role = "assistant", content = word }));
            await Task.Delay(reply.Gap, context.RequestAborted);
        }

        if (reply.Tool is { } name)
        {
            var function = new { name, arguments = reply.Arguments };
            var call = new { index = 0, id = $"call_{Guid.NewGuid():N}", type = "function", function };
            await SendAsync(Chunk(new { role = "assistant", tool_calls = new[] { call } }));
        }
    }

    private async Task WriteUsageAsync(ModelUsage? usage)
    {
        if (usage is null)
        {
            return;
        }

        var counts = new
        {
            prompt_tokens = usage.Prompt,
            completion_tokens = usage.Completion,
            total_tokens = usage.Prompt + usage.Completion,
            prompt_tokens_details = new { cached_tokens = usage.Cached },
        };
        await SendAsync(new { id = "fake", @object = "chat.completion.chunk", choices = Array.Empty<object>(), usage = counts });
    }

    private async Task SendAsync(object chunk)
    {
        await context.Response.WriteAsync($"data: {JsonSerializer.Serialize(chunk)}\n\n", context.RequestAborted);
        await context.Response.Body.FlushAsync(context.RequestAborted);
    }

    private static object Chunk(object delta, string? finish = null) => new
    {
        id = "fake",
        @object = "chat.completion.chunk",
        choices = new[] { new { index = 0, delta, finish_reason = finish } },
    };
}
