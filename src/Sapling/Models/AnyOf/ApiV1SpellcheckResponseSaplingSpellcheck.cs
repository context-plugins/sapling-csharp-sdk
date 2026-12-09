using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1SpellcheckResponseSaplingSpellcheckConverter))]
public record ApiV1SpellcheckResponseSaplingSpellcheck
{
    private readonly Optional<ApiV1SpellcheckResponse> _apiV1SpellcheckResponseValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1SpellcheckResponseSaplingSpellcheck(Optional<ApiV1SpellcheckResponse> apiV1SpellcheckResponseValue,
        Optional<JsonElement> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _apiV1SpellcheckResponseValue = apiV1SpellcheckResponseValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static ApiV1SpellcheckResponseSaplingSpellcheck ApiV1SpellcheckResponse(ApiV1SpellcheckResponse value) =>
        new(Optional<ApiV1SpellcheckResponse>.Some(value), default, default);

    public static ApiV1SpellcheckResponseSaplingSpellcheck JsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    internal static ApiV1SpellcheckResponseSaplingSpellcheck Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetApiV1SpellcheckResponse([NotNullWhen(true)] out ApiV1SpellcheckResponse? value) =>
        _apiV1SpellcheckResponseValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1SpellcheckResponseSaplingSpellcheck(ApiV1SpellcheckResponse value) =>
        ApiV1SpellcheckResponse(value);

    public TResult Match<TResult>(Func<ApiV1SpellcheckResponse, TResult> onApiV1SpellcheckResponse,
        Func<JsonElement, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1SpellcheckResponse(out var apiV1SpellcheckResponseValue) => onApiV1SpellcheckResponse(
                apiV1SpellcheckResponseValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(ApiV1SpellcheckResponseSaplingSpellcheck)} holds no value.")
        };

    public void Match(Action<ApiV1SpellcheckResponse> onApiV1SpellcheckResponse,
        Action<JsonElement> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetApiV1SpellcheckResponse(out var apiV1SpellcheckResponseValue)) onApiV1SpellcheckResponse(
            apiV1SpellcheckResponseValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1SpellcheckResponseSaplingSpellcheck)} holds no value.");
    }

    public virtual bool Equals(ApiV1SpellcheckResponseSaplingSpellcheck? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetApiV1SpellcheckResponse(out var value) => other.TryGetApiV1SpellcheckResponse(
                    out var otherValue)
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

        if (TryGetApiV1SpellcheckResponse(out var apiV1SpellcheckResponseValue))
        {
            hash.Add(0);
            hash.AddValue(apiV1SpellcheckResponseValue);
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

file sealed class ApiV1SpellcheckResponseSaplingSpellcheckConverter : JsonConverter<ApiV1SpellcheckResponseSaplingSpellcheck>
{
    public override ApiV1SpellcheckResponseSaplingSpellcheck Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ApiV1SpellcheckResponse>(root, options, out var apiV1SpellcheckResponseValue))
        {
            return ApiV1SpellcheckResponseSaplingSpellcheck.ApiV1SpellcheckResponse(apiV1SpellcheckResponseValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement>(root, options, out var jsonElementValue))
        {
            return ApiV1SpellcheckResponseSaplingSpellcheck.JsonElement(jsonElementValue);
        }
        return ApiV1SpellcheckResponseSaplingSpellcheck.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1SpellcheckResponseSaplingSpellcheck value,
        JsonSerializerOptions options)
    {
        if (value.TryGetApiV1SpellcheckResponse(out var apiV1SpellcheckResponseValue))
        {
            JsonSerializer.Serialize(writer, apiV1SpellcheckResponseValue, options);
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
                $"{nameof(ApiV1SpellcheckResponseSaplingSpellcheck)} contains no valid value to serialize.");
        }
    }
}
