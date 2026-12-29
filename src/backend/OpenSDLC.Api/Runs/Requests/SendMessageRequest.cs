using System.Text.Json.Serialization;

namespace OpenSDLC.Api.Runs.Requests;

/// <summary>Body of a message. The client chooses the id and repeats it on a retry. A question id makes it an answer.</summary>
public sealed record SendMessageRequest([property: JsonRequired] Guid Id, Guid? QuestionId, string? Text);
