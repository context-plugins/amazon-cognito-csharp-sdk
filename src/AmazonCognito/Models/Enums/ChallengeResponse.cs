using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The set of key-value pairs that provides a response to the requested challenge.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChallengeResponse>))]
public sealed class ChallengeResponse : OpenStringEnum<ChallengeResponse>
{
    private ChallengeResponse(string value) : base(value)
    {
    }

    public static readonly ChallengeResponse Success = new("Success");

    public static readonly ChallengeResponse Failure = new("Failure");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onFailure, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failure => onFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onFailure, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failure) onFailure();
        else otherwise(Value);
    }
}
