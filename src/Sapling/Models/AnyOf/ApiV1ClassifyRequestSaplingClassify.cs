using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1ClassifyRequestSaplingClassifyConverter))]
public record ApiV1ClassifyRequestSaplingClassify
{
    private readonly Optional<ApiV1ClassifyRequest> _apiV1ClassifyRequestValue;

    private readonly Optional<ApiV1ClassifyRequest1> _apiV1ClassifyRequest1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1ClassifyRequestSaplingClassify(Optional<ApiV1ClassifyRequest> apiV1ClassifyRequestValue,
        Optional<ApiV1ClassifyRequest1> apiV1ClassifyRequest1Value,
        Optional<UnknownArm> unknownValue)
    {
        _apiV1ClassifyRequestValue = apiV1ClassifyRequestValue;
        _apiV1ClassifyRequest1Value = apiV1ClassifyRequest1Value;
        _unknownValue = unknownValue;
    }

    public static ApiV1ClassifyRequestSaplingClassify ApiV1ClassifyRequest(ApiV1ClassifyRequest value) =>
        new(Optional<ApiV1ClassifyRequest>.Some(value), default, default);

    public static ApiV1ClassifyRequestSaplingClassify ApiV1ClassifyRequest1(ApiV1ClassifyRequest1 value) =>
        new(default, Optional<ApiV1ClassifyRequest1>.Some(value), default);

    internal static ApiV1ClassifyRequestSaplingClassify Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetApiV1ClassifyRequest([NotNullWhen(true)] out ApiV1ClassifyRequest? value) =>
        _apiV1ClassifyRequestValue.TryGetValue(out value);

    public bool TryGetApiV1ClassifyRequest1([NotNullWhen(true)] out ApiV1ClassifyRequest1? value) =>
        _apiV1ClassifyRequest1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1ClassifyRequestSaplingClassify(ApiV1ClassifyRequest value) =>
        ApiV1ClassifyRequest(value);

    public static implicit operator ApiV1ClassifyRequestSaplingClassify(ApiV1ClassifyRequest1 value) =>
        ApiV1ClassifyRequest1(value);

    public TResult Match<TResult>(Func<ApiV1ClassifyRequest, TResult> onApiV1ClassifyRequest,
        Func<ApiV1ClassifyRequest1, TResult> onApiV1ClassifyRequest1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1ClassifyRequest(out var apiV1ClassifyRequestValue) => onApiV1ClassifyRequest(
                apiV1ClassifyRequestValue),
            _ when TryGetApiV1ClassifyRequest1(out var apiV1ClassifyRequest1Value) => onApiV1ClassifyRequest1(
                apiV1ClassifyRequest1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1ClassifyRequestSaplingClassify)} holds no value.")
        };

    public void Match(Action<ApiV1ClassifyRequest> onApiV1ClassifyRequest,
        Action<ApiV1ClassifyRequest1> onApiV1ClassifyRequest1,
        Action<JsonElement> otherwise)
    {
        if (TryGetApiV1ClassifyRequest(out var apiV1ClassifyRequestValue)) onApiV1ClassifyRequest(
            apiV1ClassifyRequestValue);
        else if (TryGetApiV1ClassifyRequest1(out var apiV1ClassifyRequest1Value)) onApiV1ClassifyRequest1(
            apiV1ClassifyRequest1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1ClassifyRequestSaplingClassify)} holds no value.");
    }

    public virtual bool Equals(ApiV1ClassifyRequestSaplingClassify? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetApiV1ClassifyRequest(out var value) => other.TryGetApiV1ClassifyRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApiV1ClassifyRequest1(out var value) => other.TryGetApiV1ClassifyRequest1(out var otherValue)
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

        if (TryGetApiV1ClassifyRequest(out var apiV1ClassifyRequestValue))
        {
            hash.Add(0);
            hash.AddValue(apiV1ClassifyRequestValue);
        }
        else if (TryGetApiV1ClassifyRequest1(out var apiV1ClassifyRequest1Value))
        {
            hash.Add(1);
            hash.AddValue(apiV1ClassifyRequest1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1ClassifyRequestSaplingClassifyConverter : JsonConverter<ApiV1ClassifyRequestSaplingClassify>
{
    public override ApiV1ClassifyRequestSaplingClassify Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ApiV1ClassifyRequest>(root, options, out var apiV1ClassifyRequestValue))
        {
            return ApiV1ClassifyRequestSaplingClassify.ApiV1ClassifyRequest(apiV1ClassifyRequestValue);
        }
        if (JsonSerializer.TryDeserialize<ApiV1ClassifyRequest1>(root, options, out var apiV1ClassifyRequest1Value))
        {
            return ApiV1ClassifyRequestSaplingClassify.ApiV1ClassifyRequest1(apiV1ClassifyRequest1Value);
        }
        return ApiV1ClassifyRequestSaplingClassify.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1ClassifyRequestSaplingClassify value,
        JsonSerializerOptions options)
    {
        if (value.TryGetApiV1ClassifyRequest(out var apiV1ClassifyRequestValue))
        {
            JsonSerializer.Serialize(writer, apiV1ClassifyRequestValue, options);
        }
        else if (value.TryGetApiV1ClassifyRequest1(out var apiV1ClassifyRequest1Value))
        {
            JsonSerializer.Serialize(writer, apiV1ClassifyRequest1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV1ClassifyRequestSaplingClassify)} contains no valid value to serialize.");
        }
    }
}
