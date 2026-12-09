using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1SummarizeRequestSaplingSummarizeConverter))]
public record ApiV1SummarizeRequestSaplingSummarize
{
    private readonly Optional<ApiV1SummarizeRequest> _apiV1SummarizeRequestValue;

    private readonly Optional<ApiV1SummarizeRequest1> _apiV1SummarizeRequest1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1SummarizeRequestSaplingSummarize(Optional<ApiV1SummarizeRequest> apiV1SummarizeRequestValue,
        Optional<ApiV1SummarizeRequest1> apiV1SummarizeRequest1Value,
        Optional<UnknownArm> unknownValue)
    {
        _apiV1SummarizeRequestValue = apiV1SummarizeRequestValue;
        _apiV1SummarizeRequest1Value = apiV1SummarizeRequest1Value;
        _unknownValue = unknownValue;
    }

    public static ApiV1SummarizeRequestSaplingSummarize ApiV1SummarizeRequest(ApiV1SummarizeRequest value) =>
        new(Optional<ApiV1SummarizeRequest>.Some(value), default, default);

    public static ApiV1SummarizeRequestSaplingSummarize ApiV1SummarizeRequest1(ApiV1SummarizeRequest1 value) =>
        new(default, Optional<ApiV1SummarizeRequest1>.Some(value), default);

    internal static ApiV1SummarizeRequestSaplingSummarize Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetApiV1SummarizeRequest([NotNullWhen(true)] out ApiV1SummarizeRequest? value) =>
        _apiV1SummarizeRequestValue.TryGetValue(out value);

    public bool TryGetApiV1SummarizeRequest1([NotNullWhen(true)] out ApiV1SummarizeRequest1? value) =>
        _apiV1SummarizeRequest1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1SummarizeRequestSaplingSummarize(ApiV1SummarizeRequest value) =>
        ApiV1SummarizeRequest(value);

    public static implicit operator ApiV1SummarizeRequestSaplingSummarize(ApiV1SummarizeRequest1 value) =>
        ApiV1SummarizeRequest1(value);

    public TResult Match<TResult>(Func<ApiV1SummarizeRequest, TResult> onApiV1SummarizeRequest,
        Func<ApiV1SummarizeRequest1, TResult> onApiV1SummarizeRequest1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1SummarizeRequest(out var apiV1SummarizeRequestValue) => onApiV1SummarizeRequest(
                apiV1SummarizeRequestValue),
            _ when TryGetApiV1SummarizeRequest1(out var apiV1SummarizeRequest1Value) => onApiV1SummarizeRequest1(
                apiV1SummarizeRequest1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ApiV1SummarizeRequestSaplingSummarize)} holds no value.")
        };

    public void Match(Action<ApiV1SummarizeRequest> onApiV1SummarizeRequest,
        Action<ApiV1SummarizeRequest1> onApiV1SummarizeRequest1,
        Action<JsonElement> otherwise)
    {
        if (TryGetApiV1SummarizeRequest(out var apiV1SummarizeRequestValue)) onApiV1SummarizeRequest(
            apiV1SummarizeRequestValue);
        else if (TryGetApiV1SummarizeRequest1(out var apiV1SummarizeRequest1Value)) onApiV1SummarizeRequest1(
            apiV1SummarizeRequest1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ApiV1SummarizeRequestSaplingSummarize)} holds no value.");
    }

    public virtual bool Equals(ApiV1SummarizeRequestSaplingSummarize? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetApiV1SummarizeRequest(out var value) => other.TryGetApiV1SummarizeRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetApiV1SummarizeRequest1(out var value) => other.TryGetApiV1SummarizeRequest1(out var otherValue)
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

        if (TryGetApiV1SummarizeRequest(out var apiV1SummarizeRequestValue))
        {
            hash.Add(0);
            hash.AddValue(apiV1SummarizeRequestValue);
        }
        else if (TryGetApiV1SummarizeRequest1(out var apiV1SummarizeRequest1Value))
        {
            hash.Add(1);
            hash.AddValue(apiV1SummarizeRequest1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1SummarizeRequestSaplingSummarizeConverter : JsonConverter<ApiV1SummarizeRequestSaplingSummarize>
{
    public override ApiV1SummarizeRequestSaplingSummarize Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ApiV1SummarizeRequest>(root, options, out var apiV1SummarizeRequestValue))
        {
            return ApiV1SummarizeRequestSaplingSummarize.ApiV1SummarizeRequest(apiV1SummarizeRequestValue);
        }
        if (JsonSerializer.TryDeserialize<ApiV1SummarizeRequest1>(root, options, out var apiV1SummarizeRequest1Value))
        {
            return ApiV1SummarizeRequestSaplingSummarize.ApiV1SummarizeRequest1(apiV1SummarizeRequest1Value);
        }
        return ApiV1SummarizeRequestSaplingSummarize.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1SummarizeRequestSaplingSummarize value,
        JsonSerializerOptions options)
    {
        if (value.TryGetApiV1SummarizeRequest(out var apiV1SummarizeRequestValue))
        {
            JsonSerializer.Serialize(writer, apiV1SummarizeRequestValue, options);
        }
        else if (value.TryGetApiV1SummarizeRequest1(out var apiV1SummarizeRequest1Value))
        {
            JsonSerializer.Serialize(writer, apiV1SummarizeRequest1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV1SummarizeRequestSaplingSummarize)} contains no valid value to serialize.");
        }
    }
}
