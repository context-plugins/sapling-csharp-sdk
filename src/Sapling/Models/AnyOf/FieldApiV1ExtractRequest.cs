using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;
using Sapling.Core.Validation;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(FieldApiV1ExtractRequestConverter))]
public record FieldApiV1ExtractRequest
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<Field> _fieldValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private FieldApiV1ExtractRequest(Optional<string> stringValue,
        Optional<Field> fieldValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _fieldValue = fieldValue;
        _unknownValue = unknownValue;
    }

    public static FieldApiV1ExtractRequest String(string value) => new(Optional<string>.Some(value), default, default);

    public static FieldApiV1ExtractRequest Field(Field value) => new(default, Optional<Field>.Some(value), default);

    internal static FieldApiV1ExtractRequest Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetField([NotNullWhen(true)] out Field? value) => _fieldValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator FieldApiV1ExtractRequest(string value) => String(value);

    public static implicit operator FieldApiV1ExtractRequest(Field value) => Field(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<Field, TResult> onField,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetField(out var fieldValue) => onField(fieldValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(FieldApiV1ExtractRequest)} holds no value.")
        };

    public void Match(Action<string> onString, Action<Field> onField, Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetField(out var fieldValue)) onField(fieldValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(FieldApiV1ExtractRequest)} holds no value.");
    }

    public virtual bool Equals(FieldApiV1ExtractRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetField(out var value) => other.TryGetField(out var otherValue)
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
        else if (TryGetField(out var fieldValue))
        {
            hash.Add(1);
            hash.AddValue(fieldValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class FieldApiV1ExtractRequestConverter : JsonConverter<FieldApiV1ExtractRequest>
{
    public override FieldApiV1ExtractRequest Read(ref Utf8JsonReader reader,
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
                return FieldApiV1ExtractRequest.String(value);
            }
        }
        if (JsonSerializer.TryDeserialize<Field>(root, options, out var fieldValue))
        {
            return FieldApiV1ExtractRequest.Field(fieldValue);
        }
        return FieldApiV1ExtractRequest.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, FieldApiV1ExtractRequest value, JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetField(out var fieldValue))
        {
            JsonSerializer.Serialize(writer, fieldValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(FieldApiV1ExtractRequest)} contains no valid value to serialize.");
        }
    }
}
