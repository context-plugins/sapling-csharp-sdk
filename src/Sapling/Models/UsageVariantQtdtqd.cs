using System.Text.Json.Serialization;
using Sapling.Core.Models;

namespace Sapling.Models;

public record UsageVariantQtdtqd
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("characters")]
    public int? Characters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
