using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AutoVerifiedAttribute>))]
public sealed class AutoVerifiedAttribute : OpenStringEnum<AutoVerifiedAttribute>
{
    private AutoVerifiedAttribute(string value) : base(value)
    {
    }

    public static readonly AutoVerifiedAttribute PhoneNumber = new("phone_number");

    public static readonly AutoVerifiedAttribute Email = new("email");

    public TResult Match<TResult>(Func<TResult> onPhoneNumber,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onPhoneNumber, Action onEmail, Action<string> otherwise)
    {
        if (this == PhoneNumber) onPhoneNumber();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
