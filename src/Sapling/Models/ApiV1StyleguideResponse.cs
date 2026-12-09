using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models;

public record ApiV1StyleguideResponse
{
    /// <summary>
    /// Present only for a batch (<c>texts</c>) request: one entry per input text, in input order, each shaped exactly like the single-text response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Results
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public UsageVariantQtdtqd? Usage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1StyleguideResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Results.ValueEquals(other.Results)
            && Usage.ValueEquals(other.Usage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Results);
        hash.AddValue(Usage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
