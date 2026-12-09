using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Sapling.Core.ErrorResponse;
using Sapling.Core.Models;
using Sapling.Models;
using Sapling.Models.AnyOf;

namespace Sapling.Errors;

public sealed class SaplingAcceptEditError : ApiError
{
    private readonly Optional<ApiV1EditsAcceptResponseSaplingAcceptEdit> _apiV1EditsAcceptResponseSaplingAcceptEditValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<PayloadTooLarge1> _payloadTooLarge1Value;

    private readonly Optional<PaymentRequired1> _paymentRequired1Value;

    private SaplingAcceptEditError(Optional<ApiV1EditsAcceptResponseSaplingAcceptEdit> apiV1EditsAcceptResponseSaplingAcceptEditValue,
        Optional<Error> errorValue,
        Optional<PayloadTooLarge1> payloadTooLarge1Value,
        Optional<PaymentRequired1> paymentRequired1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV1EditsAcceptResponseSaplingAcceptEditValue = apiV1EditsAcceptResponseSaplingAcceptEditValue;
        _errorValue = errorValue;
        _payloadTooLarge1Value = payloadTooLarge1Value;
        _paymentRequired1Value = paymentRequired1Value;
    }

    private static SaplingAcceptEditError AsApiV1EditsAcceptResponseSaplingAcceptEdit(ApiV1EditsAcceptResponseSaplingAcceptEdit value) =>
        new(Optional<ApiV1EditsAcceptResponseSaplingAcceptEdit>.Some(value), default, default, default, default);

    private static SaplingAcceptEditError AsError(Error value) =>
        new(default, Optional<Error>.Some(value), default, default, default);

    private static SaplingAcceptEditError AsPayloadTooLarge1(PayloadTooLarge1 value) =>
        new(default, default, Optional<PayloadTooLarge1>.Some(value), default, default);

    private static SaplingAcceptEditError AsPaymentRequired1(PaymentRequired1 value) =>
        new(default, default, default, Optional<PaymentRequired1>.Some(value), default);

    private static SaplingAcceptEditError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV1EditsAcceptResponseSaplingAcceptEdit([NotNullWhen(true)] out ApiV1EditsAcceptResponseSaplingAcceptEdit? value) =>
        _apiV1EditsAcceptResponseSaplingAcceptEditValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetPayloadTooLarge1([NotNullWhen(true)] out PayloadTooLarge1? value) =>
        _payloadTooLarge1Value.TryGetValue(out value);

    public bool TryGetPaymentRequired1([NotNullWhen(true)] out PaymentRequired1? value) =>
        _paymentRequired1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV1EditsAcceptResponseSaplingAcceptEdit, TResult> onApiV1EditsAcceptResponseSaplingAcceptEdit,
        Func<Error, TResult> onError,
        Func<PayloadTooLarge1, TResult> onPayloadTooLarge1,
        Func<PaymentRequired1, TResult> onPaymentRequired1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1EditsAcceptResponseSaplingAcceptEdit(
                out var apiV1EditsAcceptResponseSaplingAcceptEditValue) => onApiV1EditsAcceptResponseSaplingAcceptEdit(
                apiV1EditsAcceptResponseSaplingAcceptEditValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetPayloadTooLarge1(out var payloadTooLarge1Value) => onPayloadTooLarge1(payloadTooLarge1Value),
            _ when TryGetPaymentRequired1(out var paymentRequired1Value) => onPaymentRequired1(paymentRequired1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SaplingAcceptEditError)} holds no value.")
        };

    public void Match(Action<ApiV1EditsAcceptResponseSaplingAcceptEdit> onApiV1EditsAcceptResponseSaplingAcceptEdit,
        Action<Error> onError,
        Action<PayloadTooLarge1> onPayloadTooLarge1,
        Action<PaymentRequired1> onPaymentRequired1,
        Action<RawError> otherwise)
    {
        if (TryGetApiV1EditsAcceptResponseSaplingAcceptEdit(
            out var apiV1EditsAcceptResponseSaplingAcceptEditValue)) onApiV1EditsAcceptResponseSaplingAcceptEdit(
            apiV1EditsAcceptResponseSaplingAcceptEditValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetPayloadTooLarge1(out var payloadTooLarge1Value)) onPayloadTooLarge1(payloadTooLarge1Value);
        else if (TryGetPaymentRequired1(out var paymentRequired1Value)) onPaymentRequired1(paymentRequired1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SaplingAcceptEditError)} holds no value.");
    }

    private static Task<SaplingAcceptEditError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV1EditsAcceptResponseSaplingAcceptEdit>().As(
                AsApiV1EditsAcceptResponseSaplingAcceptEdit),
            401 or 403 or 500 => response.Json<Error>().As(AsError),
            402 => response.Json<PaymentRequired1>().As(AsPaymentRequired1),
            413 => response.Json<PayloadTooLarge1>().As(AsPayloadTooLarge1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SaplingAcceptEditError> Response { get; } = new(Create);
}
