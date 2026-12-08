using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The recovery method that this object sets a recovery option for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name VerifiedEmail = new("verified_email");

    public static readonly Name VerifiedPhoneNumber = new("verified_phone_number");

    public static readonly Name AdminOnly = new("admin_only");

    public TResult Match<TResult>(Func<TResult> onVerifiedEmail,
        Func<TResult> onVerifiedPhoneNumber,
        Func<TResult> onAdminOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VerifiedEmail => onVerifiedEmail(),
            _ when this == VerifiedPhoneNumber => onVerifiedPhoneNumber(),
            _ when this == AdminOnly => onAdminOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerifiedEmail,
        Action onVerifiedPhoneNumber,
        Action onAdminOnly,
        Action<string> otherwise)
    {
        if (this == VerifiedEmail) onVerifiedEmail();
        else if (this == VerifiedPhoneNumber) onVerifiedPhoneNumber();
        else if (this == AdminOnly) onAdminOnly();
        else otherwise(Value);
    }
}
