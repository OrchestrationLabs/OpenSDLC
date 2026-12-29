using System.Text.Json.Serialization;

namespace OpenSDLC.Api.Runs.Requests;

/// <summary>Body of an approval. It names the plan revision the person read.</summary>
public sealed record ApprovePlanRequest([property: JsonRequired] int Revision);
