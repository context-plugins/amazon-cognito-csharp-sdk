using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AllowedFirstAuthFactor>))]
public sealed class AllowedFirstAuthFactor : OpenStringEnum<AllowedFirstAuthFactor>
{
    private AllowedFirstAuthFactor(string value) : base(value)
    {
    }

    public static readonly AllowedFirstAuthFactor Password = new("PASSWORD");

    public static readonly AllowedFirstAuthFactor EmailOtp = new("EMAIL_OTP");

    public static readonly AllowedFirstAuthFactor SmsOtp = new("SMS_OTP");

    public static readonly AllowedFirstAuthFactor WebAuthn = new("WEB_AUTHN");

    public static readonly AllowedFirstAuthFactor SoftwareToken = new("SOFTWARE_TOKEN");

    public TResult Match<TResult>(Func<TResult> onPassword,
        Func<TResult> onEmailOtp,
        Func<TResult> onSmsOtp,
        Func<TResult> onWebAuthn,
        Func<TResult> onSoftwareToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Password => onPassword(),
            _ when this == EmailOtp => onEmailOtp(),
            _ when this == SmsOtp => onSmsOtp(),
            _ when this == WebAuthn => onWebAuthn(),
            _ when this == SoftwareToken => onSoftwareToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassword,
        Action onEmailOtp,
        Action onSmsOtp,
        Action onWebAuthn,
        Action onSoftwareToken,
        Action<string> otherwise)
    {
        if (this == Password) onPassword();
        else if (this == EmailOtp) onEmailOtp();
        else if (this == SmsOtp) onSmsOtp();
        else if (this == WebAuthn) onWebAuthn();
        else if (this == SoftwareToken) onSoftwareToken();
        else otherwise(Value);
    }
}
