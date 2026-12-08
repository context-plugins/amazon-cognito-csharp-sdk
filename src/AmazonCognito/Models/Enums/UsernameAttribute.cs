using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UsernameAttribute>))]
public sealed class UsernameAttribute : OpenStringEnum<UsernameAttribute>
{
    private UsernameAttribute(string value) : base(value)
    {
    }

    public static readonly UsernameAttribute PhoneNumber = new("phone_number");

    public static readonly UsernameAttribute Email = new("email");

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
