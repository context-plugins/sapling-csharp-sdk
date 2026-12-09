using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1ToneResponseSaplingToneConverter))]
public record ApiV1ToneResponseSaplingTone
{
    private readonly Optional<ApiV1ToneResponse> _apiV1ToneResponseValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1ToneResponseSaplingTone(Optional<ApiV1ToneResponse> apiV1ToneResponseValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _apiV1ToneResponseValue = apiV1ToneResponseValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1ToneResponseSaplingTone ApiV1ToneResponse(ApiV1ToneResponse value) =>
        new(Optional<ApiV1ToneResponse>.Some(value), default, default);

    public static ApiV1ToneResponseSaplingTone JsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    internal static ApiV1ToneResponseSaplingTone Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetApiV1ToneResponse([NotNullWhen(true)] out ApiV1ToneResponse? value) =>
        _apiV1ToneResponseValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1ToneResponseSaplingTone(ApiV1ToneResponse value) => ApiV1ToneResponse(value);

    public TResult Match<TResult>(Func<ApiV1ToneResponse, TResult> onApiV1ToneResponse,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1ToneResponse(out var apiV1ToneResponseValue) => onApiV1ToneResponse(
                apiV1ToneResponseValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1ToneResponseSaplingTone)} holds no value.")
        };

    public void Match(Action<ApiV1ToneResponse> onApiV1ToneResponse,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetApiV1ToneResponse(out var apiV1ToneResponseValue)) onApiV1ToneResponse(apiV1ToneResponseValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1ToneResponseSaplingTone)} holds no value.");
    }

    public virtual bool Equals(ApiV1ToneResponseSaplingTone? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetApiV1ToneResponse(out var value) => other.TryGetApiV1ToneResponse(out var otherValue)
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

        if (TryGetApiV1ToneResponse(out var apiV1ToneResponseValue))
        {
            hash.Add(0);
            hash.AddValue(apiV1ToneResponseValue);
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

file sealed class ApiV1ToneResponseSaplingToneConverter : JsonConverter<ApiV1ToneResponseSaplingTone>
{
    public override ApiV1ToneResponseSaplingTone Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ApiV1ToneResponse>(root, options, out var apiV1ToneResponseValue))
        {
            return ApiV1ToneResponseSaplingTone.ApiV1ToneResponse(apiV1ToneResponseValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return ApiV1ToneResponseSaplingTone.JsonElement(jsonElementValue);
        }
        return ApiV1ToneResponseSaplingTone.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1ToneResponseSaplingTone value, JsonSerializerOptions options)
    {
        if (value.TryGetApiV1ToneResponse(out var apiV1ToneResponseValue))
        {
            JsonSerializer.Serialize(writer, apiV1ToneResponseValue, options);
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
            throw new JsonException($"{nameof(ApiV1ToneResponseSaplingTone)} contains no valid value to serialize.");
        }
    }
}
