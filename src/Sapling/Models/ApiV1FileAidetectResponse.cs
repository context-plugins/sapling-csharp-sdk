using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Models.Enums;

namespace Sapling.Models;

public record ApiV1FileAidetectResponse
{
    /// <summary>
    /// Share (0-1) of the text in sentences scoring &gt;= 0.5; reports partially AI-written documents whose overall score stays below 0.5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ai_fraction")]
    public double? AiFraction { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public double? Score { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score_string")]
    public string? ScoreString { get; init; }

    /// <summary>
    /// Contiguous passages of sentences scoring &gt;= 0.5, as character offsets into text, with their length-weighted score. Absent when sentence offsets are unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segments")]
    public IReadOnlyList<Segment>? Segments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentence_scores")]
    public IReadOnlyList<SentenceScore>? SentenceScores { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public UsageVariantQtdtqd? Usage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verdict")]
    public Verdict? Verdict { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1FileAidetectResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AiFraction.ValueEquals(other.AiFraction)
            && LowConfidence.ValueEquals(other.LowConfidence)
            && LowConfidenceReasons.ValueEquals(other.LowConfidenceReasons)
            && Report.ValueEquals(other.Report)
            && ReportSkipReason.ValueEquals(other.ReportSkipReason)
            && Score.ValueEquals(other.Score)
            && ScoreString.ValueEquals(other.ScoreString)
            && Segments.ValueEquals(other.Segments)
            && SentenceScores.ValueEquals(other.SentenceScores)
            && Text.ValueEquals(other.Text)
            && Usage.ValueEquals(other.Usage)
            && Verdict.ValueEquals(other.Verdict)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AiFraction);
        hash.AddValue(LowConfidence);
        hash.AddValue(LowConfidenceReasons);
        hash.AddValue(Report);
        hash.AddValue(ReportSkipReason);
        hash.AddValue(Score);
        hash.AddValue(ScoreString);
        hash.AddValue(Segments);
        hash.AddValue(SentenceScores);
        hash.AddValue(Text);
        hash.AddValue(Usage);
        hash.AddValue(Verdict);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
