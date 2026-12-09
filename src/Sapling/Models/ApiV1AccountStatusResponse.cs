using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models;

public record ApiV1AccountStatusResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("api_access")]
    public bool? ApiAccess { get; init; }

    /// <summary>
    /// Null when api_access is true, else one of key_expired, credits_depleted, subscription_expired, trial_daily_limit, monthly_billing_limit, monthly_quota_exhausted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blocked_reason")]
    public JsonElement? BlockedReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits")]
    public IReadOnlyDictionary<string, JsonElement>? Credits
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Human-readable reason, or null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public JsonElement? Message { get; init; }

    /// <summary>
    /// Seconds until the block may clear. Present only when blocked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retry_after")]
    public int? RetryAfter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscription")]
    public IReadOnlyDictionary<string, JsonElement>? Subscription
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trial")]
    public IReadOnlyDictionary<string, JsonElement>? Trial
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usage")]
    public IReadOnlyDictionary<string, JsonElement>? Usage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiV1AccountStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApiAccess.ValueEquals(other.ApiAccess)
            && BlockedReason.ValueEquals(other.BlockedReason)
            && Credits.ValueEquals(other.Credits)
            && Message.ValueEquals(other.Message)
            && RetryAfter.ValueEquals(other.RetryAfter)
            && Subscription.ValueEquals(other.Subscription)
            && Trial.ValueEquals(other.Trial)
            && Usage.ValueEquals(other.Usage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApiAccess);
        hash.AddValue(BlockedReason);
        hash.AddValue(Credits);
        hash.AddValue(Message);
        hash.AddValue(RetryAfter);
        hash.AddValue(Subscription);
        hash.AddValue(Trial);
        hash.AddValue(Usage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
