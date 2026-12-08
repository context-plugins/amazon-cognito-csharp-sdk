using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AliasAttribute>))]
public sealed class AliasAttribute : OpenStringEnum<AliasAttribute>
{
    private AliasAttribute(string value) : base(value)
    {
    }

    public static readonly AliasAttribute PhoneNumber = new("phone_number");

    public static readonly AliasAttribute Email = new("email");

    public static readonly AliasAttribute PreferredUsername = new("preferred_username");

    public TResult Match<TResult>(Func<TResult> onPhoneNumber,
        Func<TResult> onEmail,
        Func<TResult> onPreferredUsername,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == Email => onEmail(),
            _ when this == PreferredUsername => onPreferredUsername(),
            _ => otherwise(Value)
        };

    public void Match(Action onPhoneNumber, Action onEmail, Action onPreferredUsername, Action<string> otherwise)
    {
        if (this == PhoneNumber) onPhoneNumber();
        else if (this == Email) onEmail();
        else if (this == PreferredUsername) onPreferredUsername();
        else otherwise(Value);
    }
}
