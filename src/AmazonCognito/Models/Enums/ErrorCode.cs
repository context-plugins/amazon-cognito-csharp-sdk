using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The error code indicating the type of error that occurred.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode AccessDenied = new("AccessDenied");

    public static readonly ErrorCode InternalServerError = new("InternalServerError");

    public TResult Match<TResult>(Func<TResult> onAccessDenied,
        Func<TResult> onInternalServerError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == InternalServerError => onInternalServerError(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDenied, Action onInternalServerError, Action<string> otherwise)
    {
        if (this == AccessDenied) onAccessDenied();
        else if (this == InternalServerError) onInternalServerError();
        else otherwise(Value);
    }
}
