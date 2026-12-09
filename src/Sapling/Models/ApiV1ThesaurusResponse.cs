using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models;

public record ApiV1ThesaurusResponse
{
    /// <summary>
    /// [similarity, term] pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("neighbors")]
    public IReadOnlyList<IReadOnlyList<JsonElement>>? Neighbors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("synonyms")]
    public IReadOnlyList<string>? Synonyms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public UsageVariantQtdtqd? Usage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1ThesaurusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Neighbors.ValueEquals(other.Neighbors)
            && Synonyms.ValueEquals(other.Synonyms)
            && Usage.ValueEquals(other.Usage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Neighbors);
        hash.AddValue(Synonyms);
        hash.AddValue(Usage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
