using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCognito.Core.ErrorResponse;
using AmazonCognito.Core.Models;
using AmazonCognito.Models;

namespace AmazonCognito.Errors;

public sealed class SetIdentityPoolConfigurationError : ApiError
{
    private readonly Optional<CognitoSyncConcurrentModificationException> _cognitoSyncConcurrentModificationExceptionValue;

    private readonly Optional<CognitoSyncInternalErrorException> _cognitoSyncInternalErrorExceptionValue;

    private readonly Optional<CognitoSyncNotAuthorizedException> _cognitoSyncNotAuthorizedExceptionValue;

    private readonly Optional<CognitoSyncResourceNotFoundException> _cognitoSyncResourceNotFoundExceptionValue;

    private readonly Optional<CognitoSyncTooManyRequestsException> _cognitoSyncTooManyRequestsExceptionValue;

    private SetIdentityPoolConfigurationError(Optional<CognitoSyncConcurrentModificationException> cognitoSyncConcurrentModificationExceptionValue,
        Optional<CognitoSyncInternalErrorException> cognitoSyncInternalErrorExceptionValue,
        Optional<CognitoSyncNotAuthorizedException> cognitoSyncNotAuthorizedExceptionValue,
        Optional<CognitoSyncResourceNotFoundException> cognitoSyncResourceNotFoundExceptionValue,
        Optional<CognitoSyncTooManyRequestsException> cognitoSyncTooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _cognitoSyncConcurrentModificationExceptionValue = cognitoSyncConcurrentModificationExceptionValue;
        _cognitoSyncInternalErrorExceptionValue = cognitoSyncInternalErrorExceptionValue;
        _cognitoSyncNotAuthorizedExceptionValue = cognitoSyncNotAuthorizedExceptionValue;
        _cognitoSyncResourceNotFoundExceptionValue = cognitoSyncResourceNotFoundExceptionValue;
        _cognitoSyncTooManyRequestsExceptionValue = cognitoSyncTooManyRequestsExceptionValue;
    }

    private static SetIdentityPoolConfigurationError AsCognitoSyncConcurrentModificationException(CognitoSyncConcurrentModificationException value) =>
        new(
            Optional<CognitoSyncConcurrentModificationException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static SetIdentityPoolConfigurationError AsCognitoSyncInternalErrorException(CognitoSyncInternalErrorException value) =>
        new(default, Optional<CognitoSyncInternalErrorException>.Some(value), default, default, default, default);

    private static SetIdentityPoolConfigurationError AsCognitoSyncNotAuthorizedException(CognitoSyncNotAuthorizedException value) =>
        new(default, default, Optional<CognitoSyncNotAuthorizedException>.Some(value), default, default, default);

    private static SetIdentityPoolConfigurationError AsCognitoSyncResourceNotFoundException(CognitoSyncResourceNotFoundException value) =>
        new(default, default, default, Optional<CognitoSyncResourceNotFoundException>.Some(value), default, default);

    private static SetIdentityPoolConfigurationError AsCognitoSyncTooManyRequestsException(CognitoSyncTooManyRequestsException value) =>
        new(default, default, default, default, Optional<CognitoSyncTooManyRequestsException>.Some(value), default);

    private static SetIdentityPoolConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCognitoSyncConcurrentModificationException([NotNullWhen(true)] out CognitoSyncConcurrentModificationException? value) =>
        _cognitoSyncConcurrentModificationExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value) =>
        _cognitoSyncInternalErrorExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value) =>
        _cognitoSyncNotAuthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value) =>
        _cognitoSyncResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value) =>
        _cognitoSyncTooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CognitoSyncConcurrentModificationException, TResult> onCognitoSyncConcurrentModificationException,
        Func<CognitoSyncInternalErrorException, TResult> onCognitoSyncInternalErrorException,
        Func<CognitoSyncNotAuthorizedException, TResult> onCognitoSyncNotAuthorizedException,
        Func<CognitoSyncResourceNotFoundException, TResult> onCognitoSyncResourceNotFoundException,
        Func<CognitoSyncTooManyRequestsException, TResult> onCognitoSyncTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCognitoSyncConcurrentModificationException(
                out var cognitoSyncConcurrentModificationExceptionValue) => onCognitoSyncConcurrentModificationException(
                cognitoSyncConcurrentModificationExceptionValue),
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
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SetIdentityPoolConfigurationError)} holds no value.")
        };

    public void Match(Action<CognitoSyncConcurrentModificationException> onCognitoSyncConcurrentModificationException,
        Action<CognitoSyncInternalErrorException> onCognitoSyncInternalErrorException,
        Action<CognitoSyncNotAuthorizedException> onCognitoSyncNotAuthorizedException,
        Action<CognitoSyncResourceNotFoundException> onCognitoSyncResourceNotFoundException,
        Action<CognitoSyncTooManyRequestsException> onCognitoSyncTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetCognitoSyncConcurrentModificationException(
            out var cognitoSyncConcurrentModificationExceptionValue)) onCognitoSyncConcurrentModificationException(
            cognitoSyncConcurrentModificationExceptionValue);
        else if (TryGetCognitoSyncInternalErrorException(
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
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SetIdentityPoolConfigurationError)} holds no value.");
    }

    private static Task<SetIdentityPoolConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CognitoSyncConcurrentModificationException>().As(
                AsCognitoSyncConcurrentModificationException),
            403 => response.Json<CognitoSyncNotAuthorizedException>().As(AsCognitoSyncNotAuthorizedException),
            404 => response.Json<CognitoSyncResourceNotFoundException>().As(AsCognitoSyncResourceNotFoundException),
            429 => response.Json<CognitoSyncTooManyRequestsException>().As(AsCognitoSyncTooManyRequestsException),
            500 => response.Json<CognitoSyncInternalErrorException>().As(AsCognitoSyncInternalErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SetIdentityPoolConfigurationError> Response { get; } = new(Create);
}
