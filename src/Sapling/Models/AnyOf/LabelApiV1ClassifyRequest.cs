using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Core.Validation;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(LabelApiV1ClassifyRequestConverter))]
public record LabelApiV1ClassifyRequest
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<Label> _labelValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private LabelApiV1ClassifyRequest(Optional<string> stringValue,
        Optional<Label> labelValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _labelValue = labelValue;
        _unknownValue = unknownValue;
    }

    public static LabelApiV1ClassifyRequest String(string value) => new(Optional<string>.Some(value), default, default);

    public static LabelApiV1ClassifyRequest Label(Label value) => new(default, Optional<Label>.Some(value), default);

    internal static LabelApiV1ClassifyRequest Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetLabel([NotNullWhen(true)] out Label? value) => _labelValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LabelApiV1ClassifyRequest(string value) => String(value);

    public static implicit operator LabelApiV1ClassifyRequest(Label value) => Label(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<Label, TResult> onLabel,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetLabel(out var labelValue) => onLabel(labelValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(LabelApiV1ClassifyRequest)} holds no value.")
        };

    public void Match(Action<string> onString, Action<Label> onLabel, Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetLabel(out var labelValue)) onLabel(labelValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(LabelApiV1ClassifyRequest)} holds no value.");
    }

    public virtual bool Equals(LabelApiV1ClassifyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLabel(out var value) => other.TryGetLabel(out var otherValue)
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
        else if (TryGetLabel(out var labelValue))
        {
            hash.Add(1);
            hash.AddValue(labelValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LabelApiV1ClassifyRequestConverter : JsonConverter<LabelApiV1ClassifyRequest>
{
    public override LabelApiV1ClassifyRequest Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            if (value.HasMinLength(1) && value.HasMaxLength(50))
            {
                return LabelApiV1ClassifyRequest.String(value);
            }
        }
        if (JsonSerializer.TryDeserialize<Label>(root, options, out var labelValue))
        {
            return LabelApiV1ClassifyRequest.Label(labelValue);
        }
        return LabelApiV1ClassifyRequest.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LabelApiV1ClassifyRequest value, JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetLabel(out var labelValue))
        {
            JsonSerializer.Serialize(writer, labelValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(LabelApiV1ClassifyRequest)} contains no valid value to serialize.");
        }
    }
}
