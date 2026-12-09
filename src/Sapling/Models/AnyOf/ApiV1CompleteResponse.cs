using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1CompleteResponseConverter))]
public record ApiV1CompleteResponse
{
    private readonly Optional<ApiV1SentimentResponse> _apiV1SentimentResponseValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1CompleteResponse(Optional<ApiV1SentimentResponse> apiV1SentimentResponseValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _apiV1SentimentResponseValue = apiV1SentimentResponseValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1CompleteResponse ApiV1SentimentResponse(ApiV1SentimentResponse value) =>
        new(Optional<ApiV1SentimentResponse>.Some(value), default, default);

    public static ApiV1CompleteResponse JsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    internal static ApiV1CompleteResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetApiV1SentimentResponse([NotNullWhen(true)] out ApiV1SentimentResponse? value) =>
        _apiV1SentimentResponseValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1CompleteResponse(ApiV1SentimentResponse value) =>
        ApiV1SentimentResponse(value);

    public TResult Match<TResult>(Func<ApiV1SentimentResponse, TResult> onApiV1SentimentResponse,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1SentimentResponse(out var apiV1SentimentResponseValue) => onApiV1SentimentResponse(
                apiV1SentimentResponseValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1CompleteResponse)} holds no value.")
        };

    public void Match(Action<ApiV1SentimentResponse> onApiV1SentimentResponse,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetApiV1SentimentResponse(out var apiV1SentimentResponseValue)) onApiV1SentimentResponse(
            apiV1SentimentResponseValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1CompleteResponse)} holds no value.");
    }

    public virtual bool Equals(ApiV1CompleteResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetApiV1SentimentResponse(out var value) => other.TryGetApiV1SentimentResponse(out var otherValue)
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

        if (TryGetApiV1SentimentResponse(out var apiV1SentimentResponseValue))
        {
            hash.Add(0);
            hash.AddValue(apiV1SentimentResponseValue);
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

file sealed class ApiV1CompleteResponseConverter : JsonConverter<ApiV1CompleteResponse>
{
    public override ApiV1CompleteResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ApiV1SentimentResponse>(root, options, out var apiV1SentimentResponseValue))
        {
            return ApiV1CompleteResponse.ApiV1SentimentResponse(apiV1SentimentResponseValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return ApiV1CompleteResponse.JsonElement(jsonElementValue);
        }
        return ApiV1CompleteResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ApiV1CompleteResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetApiV1SentimentResponse(out var apiV1SentimentResponseValue))
        {
            JsonSerializer.Serialize(writer, apiV1SentimentResponseValue, options);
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
            throw new JsonException($"{nameof(ApiV1CompleteResponse)} contains no valid value to serialize.");
        }
    }
}
