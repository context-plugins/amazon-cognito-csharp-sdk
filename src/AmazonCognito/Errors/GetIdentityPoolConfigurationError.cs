using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCognito.Core.ErrorResponse;
using AmazonCognito.Core.Models;
using AmazonCognito.Models;

namespace AmazonCognito.Errors;

public sealed class GetIdentityPoolConfigurationError : ApiError
{
    private readonly Optional<CognitoSyncInternalErrorException> _cognitoSyncInternalErrorExceptionValue;

    private readonly Optional<CognitoSyncInvalidParameterException> _cognitoSyncInvalidParameterExceptionValue;

    private readonly Optional<CognitoSyncNotAuthorizedException> _cognitoSyncNotAuthorizedExceptionValue;

    private readonly Optional<CognitoSyncResourceNotFoundException> _cognitoSyncResourceNotFoundExceptionValue;

    private readonly Optional<CognitoSyncTooManyRequestsException> _cognitoSyncTooManyRequestsExceptionValue;

    private GetIdentityPoolConfigurationError(Optional<CognitoSyncInternalErrorException> cognitoSyncInternalErrorExceptionValue,
        Optional<CognitoSyncInvalidParameterException> cognitoSyncInvalidParameterExceptionValue,
        Optional<CognitoSyncNotAuthorizedException> cognitoSyncNotAuthorizedExceptionValue,
        Optional<CognitoSyncResourceNotFoundException> cognitoSyncResourceNotFoundExceptionValue,
        Optional<CognitoSyncTooManyRequestsException> cognitoSyncTooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _cognitoSyncInternalErrorExceptionValue = cognitoSyncInternalErrorExceptionValue;
        _cognitoSyncInvalidParameterExceptionValue = cognitoSyncInvalidParameterExceptionValue;
        _cognitoSyncNotAuthorizedExceptionValue = cognitoSyncNotAuthorizedExceptionValue;
        _cognitoSyncResourceNotFoundExceptionValue = cognitoSyncResourceNotFoundExceptionValue;
        _cognitoSyncTooManyRequestsExceptionValue = cognitoSyncTooManyRequestsExceptionValue;
    }

    private static GetIdentityPoolConfigurationError AsCognitoSyncInternalErrorException(CognitoSyncInternalErrorException value) =>
        new(Optional<CognitoSyncInternalErrorException>.Some(value), default, default, default, default, default);

    private static GetIdentityPoolConfigurationError AsCognitoSyncInvalidParameterException(CognitoSyncInvalidParameterException value) =>
        new(default, Optional<CognitoSyncInvalidParameterException>.Some(value), default, default, default, default);

    private static GetIdentityPoolConfigurationError AsCognitoSyncNotAuthorizedException(CognitoSyncNotAuthorizedException value) =>
        new(default, default, Optional<CognitoSyncNotAuthorizedException>.Some(value), default, default, default);

    private static GetIdentityPoolConfigurationError AsCognitoSyncResourceNotFoundException(CognitoSyncResourceNotFoundException value) =>
        new(default, default, default, Optional<CognitoSyncResourceNotFoundException>.Some(value), default, default);

    private static GetIdentityPoolConfigurationError AsCognitoSyncTooManyRequestsException(CognitoSyncTooManyRequestsException value) =>
        new(default, default, default, default, Optional<CognitoSyncTooManyRequestsException>.Some(value), default);

    private static GetIdentityPoolConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value) =>
        _cognitoSyncInternalErrorExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value) =>
        _cognitoSyncInvalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value) =>
        _cognitoSyncNotAuthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value) =>
        _cognitoSyncResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value) =>
        _cognitoSyncTooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CognitoSyncInternalErrorException, TResult> onCognitoSyncInternalErrorException,
        Func<CognitoSyncInvalidParameterException, TResult> onCognitoSyncInvalidParameterException,
        Func<CognitoSyncNotAuthorizedException, TResult> onCognitoSyncNotAuthorizedException,
        Func<CognitoSyncResourceNotFoundException, TResult> onCognitoSyncResourceNotFoundException,
        Func<CognitoSyncTooManyRequestsException, TResult> onCognitoSyncTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCognitoSyncInternalErrorException(
                out var cognitoSyncInternalErrorExceptionValue) => onCognitoSyncInternalErrorException(
                cognitoSyncInternalErrorExceptionValue),
            _ when TryGetCognitoSyncInvalidParameterException(
                out var cognitoSyncInvalidParameterExceptionValue) => onCognitoSyncInvalidParameterException(
                cognitoSyncInvalidParameterExceptionValue),
            _ when TryGetCognitoSyncNotAuthorizedException(
                out var cognitoSyncNotAuthorizedExceptionValue) => onCognitoSyncNotAuthorizedException(
                cognitoSyncNotAuthorizedExceptionValue),
            _ when TryGetCognitoSyncResourceNotFoundException(
                out var cognitoSyncResourceNotFoundExceptionValue) => onCognitoSyncResourceNotFoundException(
                cognitoSyncResourceNotFoundExceptionValue),
            _ when TryGetCognitoSyncTooManyRequestsException(
                out var cognitoSyncTooManyRequestsExceptionValue) => onCognitoSyncTooManyRequestsException(
                cognitoSyncTooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetIdentityPoolConfigurationError)} holds no value.")
        };

    public void Match(Action<CognitoSyncInternalErrorException> onCognitoSyncInternalErrorException,
        Action<CognitoSyncInvalidParameterException> onCognitoSyncInvalidParameterException,
        Action<CognitoSyncNotAuthorizedException> onCognitoSyncNotAuthorizedException,
        Action<CognitoSyncResourceNotFoundException> onCognitoSyncResourceNotFoundException,
        Action<CognitoSyncTooManyRequestsException> onCognitoSyncTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetCognitoSyncInternalErrorException(
            out var cognitoSyncInternalErrorExceptionValue)) onCognitoSyncInternalErrorException(
            cognitoSyncInternalErrorExceptionValue);
        else if (TryGetCognitoSyncInvalidParameterException(
            out var cognitoSyncInvalidParameterExceptionValue)) onCognitoSyncInvalidParameterException(
            cognitoSyncInvalidParameterExceptionValue);
        else if (TryGetCognitoSyncNotAuthorizedException(
            out var cognitoSyncNotAuthorizedExceptionValue)) onCognitoSyncNotAuthorizedException(
            cognitoSyncNotAuthorizedExceptionValue);
        else if (TryGetCognitoSyncResourceNotFoundException(
            out var cognitoSyncResourceNotFoundExceptionValue)) onCognitoSyncResourceNotFoundException(
            cognitoSyncResourceNotFoundExceptionValue);
        else if (TryGetCognitoSyncTooManyRequestsException(
            out var cognitoSyncTooManyRequestsExceptionValue)) onCognitoSyncTooManyRequestsException(
            cognitoSyncTooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetIdentityPoolConfigurationError)} holds no value.");
    }

    private static Task<GetIdentityPoolConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CognitoSyncInvalidParameterException>().As(AsCognitoSyncInvalidParameterException),
            403 => response.Json<CognitoSyncNotAuthorizedException>().As(AsCognitoSyncNotAuthorizedException),
            404 => response.Json<CognitoSyncResourceNotFoundException>().As(AsCognitoSyncResourceNotFoundException),
            429 => response.Json<CognitoSyncTooManyRequestsException>().As(AsCognitoSyncTooManyRequestsException),
            500 => response.Json<CognitoSyncInternalErrorException>().As(AsCognitoSyncInternalErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetIdentityPoolConfigurationError> Response { get; } = new(Create);
}
