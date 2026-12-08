using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// When required, users can only register and sign in users with passkeys that are capable of user verification. When preferred, your user pool doesn't require the use of authenticators with user verification but encourages it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserVerification>))]
public sealed class UserVerification : OpenStringEnum<UserVerification>
{
    private UserVerification(string value) : base(value)
    {
    }

    public static readonly UserVerification Required = new("required");

    public static readonly UserVerification Preferred = new("preferred");

    public TResult Match<TResult>(Func<TResult> onRequired,
        Func<TResult> onPreferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Required => onRequired(),
            _ when this == Preferred => onPreferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequired, Action onPreferred, Action<string> otherwise)
    {
        if (this == Required) onRequired();
        else if (this == Preferred) onPreferred();
        else otherwise(Value);
    }
}
