using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCognito.Core.ErrorResponse;
using AmazonCognito.Core.Models;
using AmazonCognito.Models;

namespace AmazonCognito.Errors;

public sealed class RegisterDeviceError : ApiError
{
    private readonly Optional<CognitoSyncInternalErrorException> _cognitoSyncInternalErrorExceptionValue;

    private readonly Optional<CognitoSyncNotAuthorizedException> _cognitoSyncNotAuthorizedExceptionValue;

    private readonly Optional<CognitoSyncResourceNotFoundException> _cognitoSyncResourceNotFoundExceptionValue;

    private readonly Optional<CognitoSyncTooManyRequestsException> _cognitoSyncTooManyRequestsExceptionValue;

    private readonly Optional<InvalidConfigurationException> _invalidConfigurationExceptionValue;

    private RegisterDeviceError(Optional<CognitoSyncInternalErrorException> cognitoSyncInternalErrorExceptionValue,
        Optional<CognitoSyncNotAuthorizedException> cognitoSyncNotAuthorizedExceptionValue,
        Optional<CognitoSyncResourceNotFoundException> cognitoSyncResourceNotFoundExceptionValue,
        Optional<CognitoSyncTooManyRequestsException> cognitoSyncTooManyRequestsExceptionValue,
        Optional<InvalidConfigurationException> invalidConfigurationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _cognitoSyncInternalErrorExceptionValue = cognitoSyncInternalErrorExceptionValue;
        _cognitoSyncNotAuthorizedExceptionValue = cognitoSyncNotAuthorizedExceptionValue;
        _cognitoSyncResourceNotFoundExceptionValue = cognitoSyncResourceNotFoundExceptionValue;
        _cognitoSyncTooManyRequestsExceptionValue = cognitoSyncTooManyRequestsExceptionValue;
        _invalidConfigurationExceptionValue = invalidConfigurationExceptionValue;
    }

    private static RegisterDeviceError AsCognitoSyncInternalErrorException(CognitoSyncInternalErrorException value) =>
        new(Optional<CognitoSyncInternalErrorException>.Some(value), default, default, default, default, default);

    private static RegisterDeviceError AsCognitoSyncNotAuthorizedException(CognitoSyncNotAuthorizedException value) =>
        new(default, Optional<CognitoSyncNotAuthorizedException>.Some(value), default, default, default, default);

    private static RegisterDeviceError AsCognitoSyncResourceNotFoundException(CognitoSyncResourceNotFoundException value) =>
        new(default, default, Optional<CognitoSyncResourceNotFoundException>.Some(value), default, default, default);

    private static RegisterDeviceError AsCognitoSyncTooManyRequestsException(CognitoSyncTooManyRequestsException value) =>
        new(default, default, default, Optional<CognitoSyncTooManyRequestsException>.Some(value), default, default);

    private static RegisterDeviceError AsInvalidConfigurationException(InvalidConfigurationException value) =>
        new(default, default, default, default, Optional<InvalidConfigurationException>.Some(value), default);

    private static RegisterDeviceError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value) =>
        _cognitoSyncInternalErrorExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value) =>
        _cognitoSyncNotAuthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value) =>
        _cognitoSyncResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value) =>
        _cognitoSyncTooManyRequestsExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidConfigurationException([NotNullWhen(true)] out InvalidConfigurationException? value) =>
        _invalidConfigurationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CognitoSyncInternalErrorException, TResult> onCognitoSyncInternalErrorException,
        Func<CognitoSyncNotAuthorizedException, TResult> onCognitoSyncNotAuthorizedException,
        Func<CognitoSyncResourceNotFoundException, TResult> onCognitoSyncResourceNotFoundException,
        Func<CognitoSyncTooManyRequestsException, TResult> onCognitoSyncTooManyRequestsException,
        Func<InvalidConfigurationException, TResult> onInvalidConfigurationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCognitoSyncInternalErrorException(
                out var cognitoSyncInternalErrorExceptionValue) => onCognitoSyncInternalErrorException(
                cognitoSyncInternalErrorExceptionValue),
            _ when TryGetCognitoSyncNotAuthorizedException(
                out var cognitoSyncNotAuthorizedExceptionValue) => onCognitoSyncNotAuthorizedException(
                cognitoSyncNotAuthorizedExceptionValue),
            _ when TryGetCognitoSyncResourceNotFoundException(
                out var cognitoSyncResourceNotFoundExceptionValue) => onCognitoSyncResourceNotFoundException(
                cognitoSyncResourceNotFoundExceptionValue),
            _ when TryGetCognitoSyncTooManyRequestsException(
                out var cognitoSyncTooManyRequestsExceptionValue) => onCognitoSyncTooManyRequestsException(
                cognitoSyncTooManyRequestsExceptionValue),
            _ when TryGetInvalidConfigurationException(
                out var invalidConfigurationExceptionValue) => onInvalidConfigurationException(
                invalidConfigurationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RegisterDeviceError)} holds no value.")
        };

    public void Match(Action<CognitoSyncInternalErrorException> onCognitoSyncInternalErrorException,
        Action<CognitoSyncNotAuthorizedException> onCognitoSyncNotAuthorizedException,
        Action<CognitoSyncResourceNotFoundException> onCognitoSyncResourceNotFoundException,
        Action<CognitoSyncTooManyRequestsException> onCognitoSyncTooManyRequestsException,
        Action<InvalidConfigurationException> onInvalidConfigurationException,
        Action<RawError> otherwise)
    {
        if (TryGetCognitoSyncInternalErrorException(
            out var cognitoSyncInternalErrorExceptionValue)) onCognitoSyncInternalErrorException(
            cognitoSyncInternalErrorExceptionValue);
        else if (TryGetCognitoSyncNotAuthorizedException(
            out var cognitoSyncNotAuthorizedExceptionValue)) onCognitoSyncNotAuthorizedException(
            cognitoSyncNotAuthorizedExceptionValue);
        else if (TryGetCognitoSyncResourceNotFoundException(
            out var cognitoSyncResourceNotFoundExceptionValue)) onCognitoSyncResourceNotFoundException(
            cognitoSyncResourceNotFoundExceptionValue);
        else if (TryGetCognitoSyncTooManyRequestsException(
            out var cognitoSyncTooManyRequestsExceptionValue)) onCognitoSyncTooManyRequestsException(
            cognitoSyncTooManyRequestsExceptionValue);
        else if (TryGetInvalidConfigurationException(
            out var invalidConfigurationExceptionValue)) onInvalidConfigurationException(
            invalidConfigurationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RegisterDeviceError)} holds no value.");
    }

    private static Task<RegisterDeviceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidConfigurationException>().As(AsInvalidConfigurationException),
            403 => response.Json<CognitoSyncNotAuthorizedException>().As(AsCognitoSyncNotAuthorizedException),
            404 => response.Json<CognitoSyncResourceNotFoundException>().As(AsCognitoSyncResourceNotFoundException),
            429 => response.Json<CognitoSyncTooManyRequestsException>().As(AsCognitoSyncTooManyRequestsException),
            500 => response.Json<CognitoSyncInternalErrorException>().As(AsCognitoSyncInternalErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RegisterDeviceError> Response { get; } = new(Create);
}
