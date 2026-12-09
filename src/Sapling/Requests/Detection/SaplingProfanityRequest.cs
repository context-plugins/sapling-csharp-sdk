using Sapling.Models;

namespace Sapling.Requests.Detection;

/// <summary>
/// The inputs of the SaplingProfanity operation.
/// </summary>
public sealed record SaplingProfanityRequest
{
    public required ApiV1SentimentRequest Body { get; init; }
}
