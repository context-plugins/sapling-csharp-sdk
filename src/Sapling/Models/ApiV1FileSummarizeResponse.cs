using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Models.Enums;

namespace Sapling.Models;

public record ApiV1FileSummarizeResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    public Document? Document { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key_points")]
    public IReadOnlyList<string>? KeyPoints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("length")]
    public Length? Length { get; init; }

    /// <summary>
    /// Same as <c>summary</c> (legacy key).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public UsageVariantQtdtqd? Usage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1FileSummarizeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Document.ValueEquals(other.Document)
            && KeyPoints.ValueEquals(other.KeyPoints)
            && Length.ValueEquals(other.Length)
            && Result.ValueEquals(other.Result)
            && Summary.ValueEquals(other.Summary)
            && Usage.ValueEquals(other.Usage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Document);
        hash.AddValue(KeyPoints);
        hash.AddValue(Length);
        hash.AddValue(Result);
        hash.AddValue(Summary);
        hash.AddValue(Usage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
