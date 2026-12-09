using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Core.Validation;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(RuleApiV1StyleguideRequestConverter))]
public record RuleApiV1StyleguideRequest
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<Rule> _ruleValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private RuleApiV1StyleguideRequest(Optional<string> stringValue,
        Optional<Rule> ruleValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _ruleValue = ruleValue;
        _unknownValue = unknownValue;
    }

    public static RuleApiV1StyleguideRequest String(string value) =>
        new(Optional<string>.Some(value), default, default);

    public static RuleApiV1StyleguideRequest Rule(Rule value) => new(default, Optional<Rule>.Some(value), default);

    internal static RuleApiV1StyleguideRequest Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetRule([NotNullWhen(true)] out Rule? value) => _ruleValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator RuleApiV1StyleguideRequest(string value) => String(value);

    public static implicit operator RuleApiV1StyleguideRequest(Rule value) => Rule(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<Rule, TResult> onRule,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetRule(out var ruleValue) => onRule(ruleValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(RuleApiV1StyleguideRequest)} holds no value.")
        };

    public void Match(Action<string> onString, Action<Rule> onRule, Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetRule(out var ruleValue)) onRule(ruleValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(RuleApiV1StyleguideRequest)} holds no value.");
    }

    public virtual bool Equals(RuleApiV1StyleguideRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRule(out var value) => other.TryGetRule(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetString(out var stringValue))
        {
            hash.Add(0);
            hash.AddValue(stringValue);
        }
        else if (TryGetRule(out var ruleValue))
        {
            hash.Add(1);
            hash.AddValue(ruleValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class RuleApiV1StyleguideRequestConverter : JsonConverter<RuleApiV1StyleguideRequest>
{
    public override RuleApiV1StyleguideRequest Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            if (value.HasMinLength(1) && value.HasMaxLength(80))
            {
                return RuleApiV1StyleguideRequest.String(value);
            }
        }
        if (JsonSerializer.TryDeserialize<Rule>(root, options, out var ruleValue))
        {
            return RuleApiV1StyleguideRequest.Rule(ruleValue);
        }
        return RuleApiV1StyleguideRequest.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, RuleApiV1StyleguideRequest value, JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetRule(out var ruleValue))
        {
            JsonSerializer.Serialize(writer, ruleValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(RuleApiV1StyleguideRequest)} contains no valid value to serialize.");
        }
    }
}
