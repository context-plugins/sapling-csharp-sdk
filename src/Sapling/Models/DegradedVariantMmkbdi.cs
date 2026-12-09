using System;
using System.Text.Json.Serialization;
using Sapling.Core.Models;
using Sapling.Core.Validation.Attributes;
using Sapling.Models.Enums;

namespace Sapling.Models;

public record DegradedVariantMmkbdi
{
    [JsonPropertyName("reason")]
    public required Reason Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sentences_degraded")]
    [Minimum(1)]
    public required int SentencesDegraded { get; init; }

    [JsonPropertyName("sentences_total")]
    [Minimum(1)]
    public required int SentencesTotal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
