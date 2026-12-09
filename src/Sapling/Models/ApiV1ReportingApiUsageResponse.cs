using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models;

public record ApiV1ReportingApiUsageResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("by_api_key")]
    public IReadOnlyDictionary<string, JsonElement>? ByApiKey
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("by_endpoint")]
    public IReadOnlyDictionary<string, JsonElement>? ByEndpoint
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Characters per day.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily_usage")]
    public JsonElement? DailyUsage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end_date")]
    public string? EndDate { get; init; }

    /// <summary>
    /// When usage was last aggregated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated")]
    public JsonElement? LastUpdated { get; init; }

    /// <summary>
    /// Characters per month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monthly_usage")]
    public JsonElement? MonthlyUsage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_date")]
    public string? StartDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_characters")]
    public int? TotalCharacters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_cost_usd")]
    public double? TotalCostUsd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public UsageVariantQtdtqd? Usage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1ReportingApiUsageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ByApiKey.ValueEquals(other.ByApiKey)
            && ByEndpoint.ValueEquals(other.ByEndpoint)
            && Currency.ValueEquals(other.Currency)
            && DailyUsage.ValueEquals(other.DailyUsage)
            && EndDate.ValueEquals(other.EndDate)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && MonthlyUsage.ValueEquals(other.MonthlyUsage)
            && StartDate.ValueEquals(other.StartDate)
            && TotalCharacters.ValueEquals(other.TotalCharacters)
            && TotalCostUsd.ValueEquals(other.TotalCostUsd)
            && Usage.ValueEquals(other.Usage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ByApiKey);
        hash.AddValue(ByEndpoint);
        hash.AddValue(Currency);
        hash.AddValue(DailyUsage);
        hash.AddValue(EndDate);
        hash.AddValue(LastUpdated);
        hash.AddValue(MonthlyUsage);
        hash.AddValue(StartDate);
        hash.AddValue(TotalCharacters);
        hash.AddValue(TotalCostUsd);
        hash.AddValue(Usage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
