using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1EditsResponseSaplingGrammarCheckConverter))]
public record ApiV1EditsResponseSaplingGrammarCheck
{
    private readonly Optional<ApiV1EditsResponse> _apiV1EditsResponseValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1EditsResponseSaplingGrammarCheck(Optional<ApiV1EditsResponse> apiV1EditsResponseValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _apiV1EditsResponseValue = apiV1EditsResponseValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1EditsResponseSaplingGrammarCheck ApiV1EditsResponse(ApiV1EditsResponse value) =>
        new(Optional<ApiV1EditsResponse>.Some(value), default, default);

    public static ApiV1EditsResponseSaplingGrammarCheck JsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    internal static ApiV1EditsResponseSaplingGrammarCheck Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetApiV1EditsResponse([NotNullWhen(true)] out ApiV1EditsResponse? value) =>
        _apiV1EditsResponseValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1EditsResponseSaplingGrammarCheck(ApiV1EditsResponse value) =>
        ApiV1EditsResponse(value);

    public TResult Match<TResult>(Func<ApiV1EditsResponse, TResult> onApiV1EditsResponse,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1EditsResponse(out var apiV1EditsResponseValue) => onApiV1EditsResponse(
                apiV1EditsResponseValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1EditsResponseSaplingGrammarCheck)} holds no value.")
        };

    public void Match(Action<ApiV1EditsResponse> onApiV1EditsResponse,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetApiV1EditsResponse(out var apiV1EditsResponseValue)) onApiV1EditsResponse(apiV1EditsResponseValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1EditsResponseSaplingGrammarCheck)} holds no value.");
    }

    public virtual bool Equals(ApiV1EditsResponseSaplingGrammarCheck? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetApiV1EditsResponse(out var value) => other.TryGetApiV1EditsResponse(out var otherValue)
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

        if (TryGetApiV1EditsResponse(out var apiV1EditsResponseValue))
        {
            hash.Add(0);
            hash.AddValue(apiV1EditsResponseValue);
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

file sealed class ApiV1EditsResponseSaplingGrammarCheckConverter : JsonConverter<ApiV1EditsResponseSaplingGrammarCheck>
{
    public override ApiV1EditsResponseSaplingGrammarCheck Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ApiV1EditsResponse>(root, options, out var apiV1EditsResponseValue))
        {
            return ApiV1EditsResponseSaplingGrammarCheck.ApiV1EditsResponse(apiV1EditsResponseValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return ApiV1EditsResponseSaplingGrammarCheck.JsonElement(jsonElementValue);
        }
        return ApiV1EditsResponseSaplingGrammarCheck.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1EditsResponseSaplingGrammarCheck value,
        JsonSerializerOptions options)
    {
        if (value.TryGetApiV1EditsResponse(out var apiV1EditsResponseValue))
        {
            JsonSerializer.Serialize(writer, apiV1EditsResponseValue, options);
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
                $"{nameof(ApiV1EditsResponseSaplingGrammarCheck)} contains no valid value to serialize.");
        }
    }
}
