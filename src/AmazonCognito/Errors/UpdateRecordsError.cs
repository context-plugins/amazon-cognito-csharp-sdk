using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCognito.Core.ErrorResponse;
using AmazonCognito.Core.Models;
using AmazonCognito.Models;

namespace AmazonCognito.Errors;

public sealed class UpdateRecordsError : ApiError
{
    private readonly Optional<CognitoSyncInternalErrorException> _cognitoSyncInternalErrorExceptionValue;

    private readonly Optional<CognitoSyncNotAuthorizedException> _cognitoSyncNotAuthorizedExceptionValue;

    private readonly Optional<CognitoSyncResourceConflictException> _cognitoSyncResourceConflictExceptionValue;

    private readonly Optional<CognitoSyncResourceNotFoundException> _cognitoSyncResourceNotFoundExceptionValue;

    private readonly Optional<InvalidLambdaFunctionOutputException> _invalidLambdaFunctionOutputExceptionValue;

    private readonly Optional<LambdaThrottledException> _lambdaThrottledExceptionValue;

    private UpdateRecordsError(Optional<CognitoSyncInternalErrorException> cognitoSyncInternalErrorExceptionValue,
        Optional<CognitoSyncNotAuthorizedException> cognitoSyncNotAuthorizedExceptionValue,
        Optional<CognitoSyncResourceConflictException> cognitoSyncResourceConflictExceptionValue,
        Optional<CognitoSyncResourceNotFoundException> cognitoSyncResourceNotFoundExceptionValue,
        Optional<InvalidLambdaFunctionOutputException> invalidLambdaFunctionOutputExceptionValue,
        Optional<LambdaThrottledException> lambdaThrottledExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _cognitoSyncInternalErrorExceptionValue = cognitoSyncInternalErrorExceptionValue;
        _cognitoSyncNotAuthorizedExceptionValue = cognitoSyncNotAuthorizedExceptionValue;
        _cognitoSyncResourceConflictExceptionValue = cognitoSyncResourceConflictExceptionValue;
        _cognitoSyncResourceNotFoundExceptionValue = cognitoSyncResourceNotFoundExceptionValue;
        _invalidLambdaFunctionOutputExceptionValue = invalidLambdaFunctionOutputExceptionValue;
        _lambdaThrottledExceptionValue = lambdaThrottledExceptionValue;
    }

    private static UpdateRecordsError AsCognitoSyncInternalErrorException(CognitoSyncInternalErrorException value) =>
        new(
            Optional<CognitoSyncInternalErrorException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateRecordsError AsCognitoSyncNotAuthorizedException(CognitoSyncNotAuthorizedException value) =>
        new(
            default,
            Optional<CognitoSyncNotAuthorizedException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static UpdateRecordsError AsCognitoSyncResourceConflictException(CognitoSyncResourceConflictException value) =>
        new(
            default,
            default,
            Optional<CognitoSyncResourceConflictException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateRecordsError AsCognitoSyncResourceNotFoundException(CognitoSyncResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            Optional<CognitoSyncResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static UpdateRecordsError AsInvalidLambdaFunctionOutputException(InvalidLambdaFunctionOutputException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<InvalidLambdaFunctionOutputException>.Some(value),
            default,
            default);

    private static UpdateRecordsError AsLambdaThrottledException(LambdaThrottledException value) =>
        new(default, default, default, default, default, Optional<LambdaThrottledException>.Some(value), default);

    private static UpdateRecordsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value) =>
        _cognitoSyncInternalErrorExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value) =>
        _cognitoSyncNotAuthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncResourceConflictException([NotNullWhen(true)] out CognitoSyncResourceConflictException? value) =>
        _cognitoSyncResourceConflictExceptionValue.TryGetValue(out value);

    public bool TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value) =>
        _cognitoSyncResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidLambdaFunctionOutputException([NotNullWhen(true)] out InvalidLambdaFunctionOutputException? value) =>
        _invalidLambdaFunctionOutputExceptionValue.TryGetValue(out value);

    public bool TryGetLambdaThrottledException([NotNullWhen(true)] out LambdaThrottledException? value) =>
        _lambdaThrottledExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CognitoSyncInternalErrorException, TResult> onCognitoSyncInternalErrorException,
        Func<CognitoSyncNotAuthorizedException, TResult> onCognitoSyncNotAuthorizedException,
        Func<CognitoSyncResourceConflictException, TResult> onCognitoSyncResourceConflictException,
        Func<CognitoSyncResourceNotFoundException, TResult> onCognitoSyncResourceNotFoundException,
        Func<InvalidLambdaFunctionOutputException, TResult> onInvalidLambdaFunctionOutputException,
        Func<LambdaThrottledException, TResult> onLambdaThrottledException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCognitoSyncInternalErrorException(
                out var cognitoSyncInternalErrorExceptionValue) => onCognitoSyncInternalErrorException(
                cognitoSyncInternalErrorExceptionValue),
            _ when TryGetCognitoSyncNotAuthorizedException(
                out var cognitoSyncNotAuthorizedExceptionValue) => onCognitoSyncNotAuthorizedException(
                cognitoSyncNotAuthorizedExceptionValue),
            _ when TryGetCognitoSyncResourceConflictException(
                out var cognitoSyncResourceConflictExceptionValue) => onCognitoSyncResourceConflictException(
                cognitoSyncResourceConflictExceptionValue),
            _ when TryGetCognitoSyncResourceNotFoundException(
                out var cognitoSyncResourceNotFoundExceptionValue) => onCognitoSyncResourceNotFoundException(
                cognitoSyncResourceNotFoundExceptionValue),
            _ when TryGetInvalidLambdaFunctionOutputException(
                out var invalidLambdaFunctionOutputExceptionValue) => onInvalidLambdaFunctionOutputException(
                invalidLambdaFunctionOutputExceptionValue),
            _ when TryGetLambdaThrottledException(out var lambdaThrottledExceptionValue) => onLambdaThrottledException(
                lambdaThrottledExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateRecordsError)} holds no value.")
        };

    public void Match(Action<CognitoSyncInternalErrorException> onCognitoSyncInternalErrorException,
        Action<CognitoSyncNotAuthorizedException> onCognitoSyncNotAuthorizedException,
        Action<CognitoSyncResourceConflictException> onCognitoSyncResourceConflictException,
        Action<CognitoSyncResourceNotFoundException> onCognitoSyncResourceNotFoundException,
        Action<InvalidLambdaFunctionOutputException> onInvalidLambdaFunctionOutputException,
        Action<LambdaThrottledException> onLambdaThrottledException,
        Action<RawError> otherwise)
    {
        if (TryGetCognitoSyncInternalErrorException(
            out var cognitoSyncInternalErrorExceptionValue)) onCognitoSyncInternalErrorException(
            cognitoSyncInternalErrorExceptionValue);
        else if (TryGetCognitoSyncNotAuthorizedException(
            out var cognitoSyncNotAuthorizedExceptionValue)) onCognitoSyncNotAuthorizedException(
            cognitoSyncNotAuthorizedExceptionValue);
        else if (TryGetCognitoSyncResourceConflictException(
            out var cognitoSyncResourceConflictExceptionValue)) onCognitoSyncResourceConflictException(
            cognitoSyncResourceConflictExceptionValue);
        else if (TryGetCognitoSyncResourceNotFoundException(
            out var cognitoSyncResourceNotFoundExceptionValue)) onCognitoSyncResourceNotFoundException(
            cognitoSyncResourceNotFoundExceptionValue);
        else if (TryGetInvalidLambdaFunctionOutputException(
            out var invalidLambdaFunctionOutputExceptionValue)) onInvalidLambdaFunctionOutputException(
            invalidLambdaFunctionOutputExceptionValue);
        else if (TryGetLambdaThrottledException(out var lambdaThrottledExceptionValue)) onLambdaThrottledException(
            lambdaThrottledExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateRecordsError)} holds no value.");
    }

    private static Task<UpdateRecordsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidLambdaFunctionOutputException>().As(AsInvalidLambdaFunctionOutputException),
            403 => response.Json<CognitoSyncNotAuthorizedException>().As(AsCognitoSyncNotAuthorizedException),
            404 => response.Json<CognitoSyncResourceNotFoundException>().As(AsCognitoSyncResourceNotFoundException),
            409 => response.Json<CognitoSyncResourceConflictException>().As(AsCognitoSyncResourceConflictException),
            429 => response.Json<LambdaThrottledException>().As(AsLambdaThrottledException),
            500 => response.Json<CognitoSyncInternalErrorException>().As(AsCognitoSyncInternalErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateRecordsError> Response { get; } = new(Create);
}
