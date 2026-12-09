using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Sapling.Core.ErrorResponse;
using Sapling.Core.Models;
using Sapling.Models;

namespace Sapling.Errors;

public sealed class SaplingSummarizeFileError : ApiError
{
    private readonly Optional<ApiV1FileExtract400Error1> _apiV1FileExtract400Error1Value;

    private readonly Optional<ApiV1FileExtract413Error1> _apiV1FileExtract413Error1Value;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<PaymentRequired1> _paymentRequired1Value;

    private readonly Optional<RateLimited1> _rateLimited1Value;

    private SaplingSummarizeFileError(Optional<ApiV1FileExtract400Error1> apiV1FileExtract400Error1Value,
        Optional<ApiV1FileExtract413Error1> apiV1FileExtract413Error1Value,
        Optional<Error> errorValue,
        Optional<PaymentRequired1> paymentRequired1Value,
        Optional<RateLimited1> rateLimited1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV1FileExtract400Error1Value = apiV1FileExtract400Error1Value;
        _apiV1FileExtract413Error1Value = apiV1FileExtract413Error1Value;
        _errorValue = errorValue;
        _paymentRequired1Value = paymentRequired1Value;
        _rateLimited1Value = rateLimited1Value;
    }

    private static SaplingSummarizeFileError AsApiV1FileExtract400Error1(ApiV1FileExtract400Error1 value) =>
        new(Optional<ApiV1FileExtract400Error1>.Some(value), default, default, default, default, default);

    private static SaplingSummarizeFileError AsApiV1FileExtract413Error1(ApiV1FileExtract413Error1 value) =>
        new(default, Optional<ApiV1FileExtract413Error1>.Some(value), default, default, default, default);

    private static SaplingSummarizeFileError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default, default, default);

    private static SaplingSummarizeFileError AsPaymentRequired1(PaymentRequired1 value) =>
        new(default, default, default, Optional<PaymentRequired1>.Some(value), default, default);

    private static SaplingSummarizeFileError AsRateLimited1(RateLimited1 value) =>
        new(default, default, default, default, Optional<RateLimited1>.Some(value), default);

    private static SaplingSummarizeFileError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV1FileExtract400Error1([NotNullWhen(true)] out ApiV1FileExtract400Error1? value) =>
        _apiV1FileExtract400Error1Value.TryGetValue(out value);

    public bool TryGetApiV1FileExtract413Error1([NotNullWhen(true)] out ApiV1FileExtract413Error1? value) =>
        _apiV1FileExtract413Error1Value.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetPaymentRequired1([NotNullWhen(true)] out PaymentRequired1? value) =>
        _paymentRequired1Value.TryGetValue(out value);

    public bool TryGetRateLimited1([NotNullWhen(true)] out RateLimited1? value) =>
        _rateLimited1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV1FileExtract400Error1, TResult> onApiV1FileExtract400Error1,
        Func<ApiV1FileExtract413Error1, TResult> onApiV1FileExtract413Error1,
        Func<Error, TResult> onError,
        Func<PaymentRequired1, TResult> onPaymentRequired1,
        Func<RateLimited1, TResult> onRateLimited1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV1FileExtract400Error1(
                out var apiV1FileExtract400Error1Value) => onApiV1FileExtract400Error1(apiV1FileExtract400Error1Value),
            _ when TryGetApiV1FileExtract413Error1(
                out var apiV1FileExtract413Error1Value) => onApiV1FileExtract413Error1(apiV1FileExtract413Error1Value),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetPaymentRequired1(out var paymentRequired1Value) => onPaymentRequired1(paymentRequired1Value),
            _ when TryGetRateLimited1(out var rateLimited1Value) => onRateLimited1(rateLimited1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SaplingSummarizeFileError)} holds no value.")
        };

    public void Match(Action<ApiV1FileExtract400Error1> onApiV1FileExtract400Error1,
        Action<ApiV1FileExtract413Error1> onApiV1FileExtract413Error1,
        Action<Error> onError,
        Action<PaymentRequired1> onPaymentRequired1,
        Action<RateLimited1> onRateLimited1,
        Action<RawError> otherwise)
    {
        if (TryGetApiV1FileExtract400Error1(out var apiV1FileExtract400Error1Value)) onApiV1FileExtract400Error1(
            apiV1FileExtract400Error1Value);
        else if (TryGetApiV1FileExtract413Error1(out var apiV1FileExtract413Error1Value)) onApiV1FileExtract413Error1(
            apiV1FileExtract413Error1Value);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetPaymentRequired1(out var paymentRequired1Value)) onPaymentRequired1(paymentRequired1Value);
        else if (TryGetRateLimited1(out var rateLimited1Value)) onRateLimited1(rateLimited1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SaplingSummarizeFileError)} holds no value.");
    }

    private static Task<SaplingSummarizeFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV1FileExtract400Error1>().As(AsApiV1FileExtract400Error1),
            401 or 403 or 500 or 502 => response.Json<Error>().As(AsError),
            402 => response.Json<PaymentRequired1>().As(AsPaymentRequired1),
            413 => response.Json<ApiV1FileExtract413Error1>().As(AsApiV1FileExtract413Error1),
            429 => response.Json<RateLimited1>().As(AsRateLimited1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SaplingSummarizeFileError> Response { get; } = new(Create);
}
