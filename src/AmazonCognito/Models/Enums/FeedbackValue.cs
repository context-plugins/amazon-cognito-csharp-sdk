using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Your feedback to the authentication event. When you provide a FeedbackValue value of valid, you tell Amazon Cognito that you trust a user session where Amazon Cognito has evaluated some level of risk. When you provide a FeedbackValue value of invalid, you tell Amazon Cognito that you don't trust a user session, or you don't believe that Amazon Cognito evaluated a high-enough risk level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeedbackValue>))]
public sealed class FeedbackValue : OpenStringEnum<FeedbackValue>
{
    private FeedbackValue(string value) : base(value)
    {
    }

    public static readonly FeedbackValue Valid = new("Valid");

    public static readonly FeedbackValue Invalid = new("Invalid");

    public TResult Match<TResult>(Func<TResult> onValid, Func<TResult> onInvalid, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid, Action onInvalid, Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else otherwise(Value);
    }
}
