using Sapling.Models.AnyOf;

namespace Sapling.Requests.Detection;

/// <summary>
/// The inputs of the SaplingAiDetect operation.
/// </summary>
public sealed record SaplingAiDetectRequest
{
    public required ApiV1AidetectRequestSaplingAiDetect Body { get; init; }
}
