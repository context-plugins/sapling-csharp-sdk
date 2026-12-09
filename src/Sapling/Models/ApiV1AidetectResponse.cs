using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Models.Enums;

namespace Sapling.Models;

public record ApiV1AidetectResponse
{
    /// <summary>
    /// True when the input is of a kind with a higher false-positive rate; see low_confidence_reasons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low_confidence")]
    public bool? LowConfidence { get; init; }

    /// <summary>
    /// short_text: under 500 characters. list_format: mostly bullet or numbered lines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low_confidence_reasons")]
    public IReadOnlyList<LowConfidenceReason>? LowConfidenceReasons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("report")]
    public ReportVariantKsczca? Report { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("report_skip_reason")]
    public ReportSkipReason? ReportSkipReason { get; init; }

    /// <summary>
    /// Present only for a batch (<c>texts</c>) request: one entry per input text, in input order, each shaped exactly like the single-text response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<Result>? Results { get; init; }

    /// <summary>
    /// Contiguous passages of sentences scoring &gt;= 0.5, as character offsets into text, with their length-weighted score. Absent when sentence offsets are unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segments")]
    public IReadOnlyList<Segment>? Segments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public UsageVariantQtdtqd? Usage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verdict")]
    public Verdict? Verdict { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1AidetectResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LowConfidence.ValueEquals(other.LowConfidence)
            && LowConfidenceReasons.ValueEquals(other.LowConfidenceReasons)
            && Report.ValueEquals(other.Report)
            && ReportSkipReason.ValueEquals(other.ReportSkipReason)
            && Results.ValueEquals(other.Results)
            && Segments.ValueEquals(other.Segments)
            && Usage.ValueEquals(other.Usage)
            && Verdict.ValueEquals(other.Verdict)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LowConfidence);
        hash.AddValue(LowConfidenceReasons);
        hash.AddValue(Report);
        hash.AddValue(ReportSkipReason);
        hash.AddValue(Results);
        hash.AddValue(Segments);
        hash.AddValue(Usage);
        hash.AddValue(Verdict);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
