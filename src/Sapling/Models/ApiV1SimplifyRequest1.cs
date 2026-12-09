using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Models.Enums;

namespace Sapling.Models;

public record ApiV1SimplifyRequest1
{
    /// <summary>
    /// Sapling API key. Required when no "Authorization: Bearer &lt;key&gt;" header is sent; when both are sent, the body key takes precedence over the header.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>
    /// ISO 639-1 code used to pick the readability formula for the before/after scores and the billed language. Omit for auto-detection (falls back to "en"). The rewrite itself always stays in the text's own language.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lang")]
    [StringLength(20, MinimumLength = 2)]
    [RegularExpression("\\S")]
    public string? Lang { get; init; }

    /// <summary>
    /// Terms the rewrite must keep exactly as written (product names, defined legal terms).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preserve_terms")]
    [MaxLength(20)]
    public IReadOnlyList<string>? PreserveTerms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reading_level")]
    public ReadingLevel? ReadingLevel { get; init; }

    /// <summary>
    /// When true, a successful JSON-object response additionally carries "usage": {"characters": &lt;n&gt;} — the billable character count this request submitted (0 for unbilled requests; the 2.5x adjustment for logographic languages is included, so CJK requests report more than their raw length). Repeat texts inside the billing deduplication window are still counted here even though they are not re-charged, so the number is an upper bound on the final charge. Responses whose body is not a JSON object (e.g. bare-array response formats) cannot carry the field. An existing usage field (such as account/status or completion token usage) is preserved unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("return_usage")]
    public bool? ReturnUsage { get; init; } = false;

    /// <summary>
    /// The text to simplify. Sent to the model as-is — markup and line structure are preserved, not stripped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    [StringLength(5000, MinimumLength = 1)]
    [RegularExpression("\\S")]
    public string? Text { get; init; }

    /// <summary>
    /// Batch form: 1 to 10 texts, each processed with the same options as a single request. Send exactly one of <c>text</c> or <c>texts</c>; the response is then {"results": [...]}, one single-text response per input text in input order. Size limits are on the endpoint's docs page -- most cap the combined length of all items at the single-text limit.
    /// </summary>
    [JsonPropertyName("texts")]
    [MinLength(1)]
    [MaxLength(10)]
    public required IReadOnlyList<string> Texts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1SimplifyRequest1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Lang.ValueEquals(other.Lang)
            && PreserveTerms.ValueEquals(other.PreserveTerms)
            && ReadingLevel.ValueEquals(other.ReadingLevel)
            && ReturnUsage.ValueEquals(other.ReturnUsage)
            && Text.ValueEquals(other.Text)
            && Texts.ValueEquals(other.Texts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Lang);
        hash.AddValue(PreserveTerms);
        hash.AddValue(ReadingLevel);
        hash.AddValue(ReturnUsage);
        hash.AddValue(Text);
        hash.AddValue(Texts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
