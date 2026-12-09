using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1EditsResponseSaplingGrammarCheckAnyOfConverter))]
public record ApiV1EditsResponseSaplingGrammarCheckAnyOf
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1EditsResponseSaplingGrammarCheckAnyOf(Optional<Error> errorValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _errorValue = errorValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1EditsResponseSaplingGrammarCheckAnyOf Error(Error value) =>
        new(Optional<Error>.Some(value), default, default);

    public static ApiV1EditsResponseSaplingGrammarCheckAnyOf JsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    internal static ApiV1EditsResponseSaplingGrammarCheckAnyOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1EditsResponseSaplingGrammarCheckAnyOf(Error value) => Error(value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(ApiV1EditsResponseSaplingGrammarCheckAnyOf)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<JsonElement> onJsonElement, Action<JsonElement> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(ApiV1EditsResponseSaplingGrammarCheckAnyOf)} holds no value.");
    }

    public virtual bool Equals(ApiV1EditsResponseSaplingGrammarCheckAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetError(out var value) => other.TryGetError(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJsonElement(out var value) => other.TryGetJsonElement(out var otherValue)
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

        if (TryGetError(out var errorValue))
        {
            hash.Add(0);
            hash.AddValue(errorValue);
        }
        else if (TryGetJsonElement(out var jsonElementValue))
        {
            hash.Add(1);
            hash.AddValue(jsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1EditsResponseSaplingGrammarCheckAnyOfConverter : JsonConverter<ApiV1EditsResponseSaplingGrammarCheckAnyOf>
{
    public override ApiV1EditsResponseSaplingGrammarCheckAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Error>(root, options, out var errorValue))
        {
            return ApiV1EditsResponseSaplingGrammarCheckAnyOf.Error(errorValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return ApiV1EditsResponseSaplingGrammarCheckAnyOf.JsonElement(jsonElementValue);
        }
        return ApiV1EditsResponseSaplingGrammarCheckAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1EditsResponseSaplingGrammarCheckAnyOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetError(out var errorValue))
        {
            JsonSerializer.Serialize(writer, errorValue, options);
        }
        else if (value.TryGetJsonElement(out var jsonElementValue))
        {
            JsonSerializer.Serialize(writer, jsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV1EditsResponseSaplingGrammarCheckAnyOf)} contains no valid value to serialize.");
        }
    }
}
