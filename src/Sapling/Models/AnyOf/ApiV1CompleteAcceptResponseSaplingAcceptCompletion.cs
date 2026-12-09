using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sapling.Core.Extensions;
using Sapling.Core.Models;

namespace Sapling.Models.AnyOf;

[JsonConverter(typeof(ApiV1CompleteAcceptResponseSaplingAcceptCompletionConverter))]
public record ApiV1CompleteAcceptResponseSaplingAcceptCompletion
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<PayloadTooLarge1> _payloadTooLarge1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private ApiV1CompleteAcceptResponseSaplingAcceptCompletion(Optional<Error> errorValue,
        Optional<PayloadTooLarge1> payloadTooLarge1Value,
        Optional<UnknownArm> unknownValue)
    {
        _errorValue = errorValue;
        _payloadTooLarge1Value = payloadTooLarge1Value;
        _unknownValue = unknownValue;
    }

    public static ApiV1CompleteAcceptResponseSaplingAcceptCompletion Error(Error value) =>
        new(Optional<Error>.Some(value), default, default);

    public static ApiV1CompleteAcceptResponseSaplingAcceptCompletion PayloadTooLarge1(PayloadTooLarge1 value) =>
        new(default, Optional<PayloadTooLarge1>.Some(value), default);

    internal static ApiV1CompleteAcceptResponseSaplingAcceptCompletion Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetPayloadTooLarge1([NotNullWhen(true)] out PayloadTooLarge1? value) =>
        _payloadTooLarge1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ApiV1CompleteAcceptResponseSaplingAcceptCompletion(Error value) => Error(value);

    public static implicit operator ApiV1CompleteAcceptResponseSaplingAcceptCompletion(PayloadTooLarge1 value) =>
        PayloadTooLarge1(value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<PayloadTooLarge1, TResult> onPayloadTooLarge1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetPayloadTooLarge1(out var payloadTooLarge1Value) => onPayloadTooLarge1(payloadTooLarge1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(ApiV1CompleteAcceptResponseSaplingAcceptCompletion)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<PayloadTooLarge1> onPayloadTooLarge1, Action<JsonElement> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetPayloadTooLarge1(out var payloadTooLarge1Value)) onPayloadTooLarge1(payloadTooLarge1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(ApiV1CompleteAcceptResponseSaplingAcceptCompletion)} holds no value.");
    }

    public virtual bool Equals(ApiV1CompleteAcceptResponseSaplingAcceptCompletion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetError(out var value) => other.TryGetError(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetPayloadTooLarge1(out var value) => other.TryGetPayloadTooLarge1(out var otherValue)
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
        else if (TryGetPayloadTooLarge1(out var payloadTooLarge1Value))
        {
            hash.Add(1);
            hash.AddValue(payloadTooLarge1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ApiV1CompleteAcceptResponseSaplingAcceptCompletionConverter : JsonConverter<ApiV1CompleteAcceptResponseSaplingAcceptCompletion>
{
    public override ApiV1CompleteAcceptResponseSaplingAcceptCompletion Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Error>(root, options, out var errorValue))
        {
            return ApiV1CompleteAcceptResponseSaplingAcceptCompletion.Error(errorValue);
        }
        if (JsonSerializer.TryDeserialize<PayloadTooLarge1>(root, options, out var payloadTooLarge1Value))
        {
            return ApiV1CompleteAcceptResponseSaplingAcceptCompletion.PayloadTooLarge1(payloadTooLarge1Value);
        }
        return ApiV1CompleteAcceptResponseSaplingAcceptCompletion.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ApiV1CompleteAcceptResponseSaplingAcceptCompletion value,
        JsonSerializerOptions options)
    {
        if (value.TryGetError(out var errorValue))
        {
            JsonSerializer.Serialize(writer, errorValue, options);
        }
        else if (value.TryGetPayloadTooLarge1(out var payloadTooLarge1Value))
        {
            JsonSerializer.Serialize(writer, payloadTooLarge1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ApiV1CompleteAcceptResponseSaplingAcceptCompletion)} contains no valid value to serialize.");
        }
    }
}
