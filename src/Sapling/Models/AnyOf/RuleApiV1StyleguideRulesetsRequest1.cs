using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Core.Validation;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(RuleApiV1StyleguideRulesetsRequest1Converter))]
public record RuleApiV1StyleguideRulesetsRequest1
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<Rule3> _rule3Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private RuleApiV1StyleguideRulesetsRequest1(Optional<string> stringValue,
        Optional<Rule3> rule3Value,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _rule3Value = rule3Value;
        _unknownValue = unknownValue;
    }

    public static RuleApiV1StyleguideRulesetsRequest1 String(string value) =>
        new(Optional<string>.Some(value), default, default);

    public static RuleApiV1StyleguideRulesetsRequest1 Rule3(Rule3 value) =>
        new(default, Optional<Rule3>.Some(value), default);

    internal static RuleApiV1StyleguideRulesetsRequest1 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetRule3([NotNullWhen(true)] out Rule3? value) => _rule3Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator RuleApiV1StyleguideRulesetsRequest1(string value) => String(value);

    public static implicit operator RuleApiV1StyleguideRulesetsRequest1(Rule3 value) => Rule3(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<Rule3, TResult> onRule3,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetRule3(out var rule3Value) => onRule3(rule3Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(RuleApiV1StyleguideRulesetsRequest1)} holds no value.")
        };

    public void Match(Action<string> onString, Action<Rule3> onRule3, Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetRule3(out var rule3Value)) onRule3(rule3Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(RuleApiV1StyleguideRulesetsRequest1)} holds no value.");
    }

    public virtual bool Equals(RuleApiV1StyleguideRulesetsRequest1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRule3(out var value) => other.TryGetRule3(out var otherValue)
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
        else if (TryGetRule3(out var rule3Value))
        {
            hash.Add(1);
            hash.AddValue(rule3Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class RuleApiV1StyleguideRulesetsRequest1Converter : JsonConverter<RuleApiV1StyleguideRulesetsRequest1>
{
    public override RuleApiV1StyleguideRulesetsRequest1 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            if (value.HasMaxLength(80))
            {
                return RuleApiV1StyleguideRulesetsRequest1.String(value);
            }
        }
        if (JsonSerializer.TryDeserialize<Rule3>(root, options, out var rule3Value))
        {
            return RuleApiV1StyleguideRulesetsRequest1.Rule3(rule3Value);
        }
        return RuleApiV1StyleguideRulesetsRequest1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        RuleApiV1StyleguideRulesetsRequest1 value,
        JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetRule3(out var rule3Value))
        {
            JsonSerializer.Serialize(writer, rule3Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(RuleApiV1StyleguideRulesetsRequest1)} contains no valid value to serialize.");
        }
    }
}
