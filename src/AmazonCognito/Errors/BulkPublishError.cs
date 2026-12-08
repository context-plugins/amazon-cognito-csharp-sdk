using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCognito.Core.ErrorResponse;
using AmazonCognito.Core.Models;
using AmazonCognito.Models;

namespace AmazonCognito.Errors;

public sealed class BulkPublishError : ApiError
{
    private readonly Optional<AlreadyStreamedException> _alreadyStreamedExceptionValue;

    private readonly Optional<CognitoSyncInternalErrorException> _cognitoSyncInternalErrorExceptionValue;

    private readonly Optional<CognitoSyncNotAuthorizedException> _cognitoSyncNotAuthorizedExceptionValue;

    private readonly Optional<CognitoSyncResourceNotFoundException> _cognitoSyncResourceNotFoundExceptionValue;

    private BulkPublishError(Optional<AlreadyStreamedException> alreadyStreamedExceptionValue,
        Optional<CognitoSyncInternalErrorException> cognitoSyncInternalErrorExceptionValue,
        Optional<CognitoSyncNotAuthorizedException> cognitoSyncNotAuthorizedExceptionValue,
        Optional<CognitoSyncResourceNotFoundException> cognitoSyncResourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _alreadyStreamedExceptionValue = alreadyStreamedExceptionValue;
        _cognitoSyncInternalErrorExceptionValue = cognitoSyncInternalErrorExceptionValue;
        _cognitoSyncNotAuthorizedExceptionValue = cognitoSyncNotAuthorizedExceptionValue;
        _cognitoSyncResourceNotFoundExceptionValue = cognitoSyncResourceNotFoundExceptionValue;
    }

    private static BulkPublishError AsAlreadyStreamedException(AlreadyStreamedException value) =>
        new(Optional<AlreadyStreamedException>.Some(value), default, default, default, default);

    private static BulkPublishError AsCognitoSyncInternalErrorException(CognitoSyncInternalErrorException value) =>
        new(default, Optional<CognitoSyncInternalErrorException>.Some(value), default, default, default);

    private static BulkPublishError AsCognitoSyncNotAuthorizedException(CognitoSyncNotAuthorizedException value) =>
        new(default, default, Optional<CognitoSyncNotAuthorizedException>.Some(value), default, default);

    private static BulkPublishError AsCognitoSyncResourceNotFoundException(CognitoSyncResourceNotFoundException value) =>
        new(default, default, default, Optional<CognitoSyncResourceNotFoundException>.Some(value), default);

    private static BulkPublishError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAlreadyStreamedException([NotNullWhen(true)] out AlreadyStreamedException? value) =>
        _alreadyStreamedExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value) =>
        _cognitoSyncInternalErrorExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value) =>
        _cognitoSyncNotAuthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value) =>
        _cognitoSyncResourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AlreadyStreamedException, TResult> onAlreadyStreamedException,
        Func<CognitoSyncInternalErrorException, TResult> onCognitoSyncInternalErrorException,
        Func<CognitoSyncNotAuthorizedException, TResult> onCognitoSyncNotAuthorizedException,
        Func<CognitoSyncResourceNotFoundException, TResult> onCognitoSyncResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAlreadyStreamedException(out var alreadyStreamedExceptionValue) => onAlreadyStreamedException(
                alreadyStreamedExceptionValue),
            _ when TryGetCognitoSyncInternalErrorException(
                out var cognitoSyncInternalErrorExceptionValue) => onCognitoSyncInternalErrorException(
                cognitoSyncInternalErrorExceptionValue),
            _ when TryGetCognitoSyncNotAuthorizedException(
                out var cognitoSyncNotAuthorizedExceptionValue) => onCognitoSyncNotAuthorizedException(
                cognitoSyncNotAuthorizedExceptionValue),
            _ when TryGetCognitoSyncResourceNotFoundException(
                out var cognitoSyncResourceNotFoundExceptionValue) => onCognitoSyncResourceNotFoundException(
                cognitoSyncResourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BulkPublishError)} holds no value.")
        };

    public void Match(Action<AlreadyStreamedException> onAlreadyStreamedException,
        Action<CognitoSyncInternalErrorException> onCognitoSyncInternalErrorException,
        Action<CognitoSyncNotAuthorizedException> onCognitoSyncNotAuthorizedException,
        Action<CognitoSyncResourceNotFoundException> onCognitoSyncResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetAlreadyStreamedException(out var alreadyStreamedExceptionValue)) onAlreadyStreamedException(
            alreadyStreamedExceptionValue);
        else if (TryGetCognitoSyncInternalErrorException(
            out var cognitoSyncInternalErrorExceptionValue)) onCognitoSyncInternalErrorException(
            cognitoSyncInternalErrorExceptionValue);
        else if (TryGetCognitoSyncNotAuthorizedException(
            out var cognitoSyncNotAuthorizedExceptionValue)) onCognitoSyncNotAuthorizedException(
            cognitoSyncNotAuthorizedExceptionValue);
        else if (TryGetCognitoSyncResourceNotFoundException(
            out var cognitoSyncResourceNotFoundExceptionValue)) onCognitoSyncResourceNotFoundException(
            cognitoSyncResourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BulkPublishError)} holds no value.");
    }

    private static Task<BulkPublishError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<AlreadyStreamedException>().As(AsAlreadyStreamedException),
            403 => response.Json<CognitoSyncNotAuthorizedException>().As(AsCognitoSyncNotAuthorizedException),
            404 => response.Json<CognitoSyncResourceNotFoundException>().As(AsCognitoSyncResourceNotFoundException),
            500 => response.Json<CognitoSyncInternalErrorException>().As(AsCognitoSyncInternalErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BulkPublishError> Response { get; } = new(Create);
}
