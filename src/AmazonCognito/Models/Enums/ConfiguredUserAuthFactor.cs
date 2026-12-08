using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConfiguredUserAuthFactor>))]
public sealed class ConfiguredUserAuthFactor : OpenStringEnum<ConfiguredUserAuthFactor>
{
    private ConfiguredUserAuthFactor(string value) : base(value)
    {
    }

    public static readonly ConfiguredUserAuthFactor Password = new("PASSWORD");

    public static readonly ConfiguredUserAuthFactor EmailOtp = new("EMAIL_OTP");

    public static readonly ConfiguredUserAuthFactor SmsOtp = new("SMS_OTP");

    public static readonly ConfiguredUserAuthFactor WebAuthn = new("WEB_AUTHN");

    public static readonly ConfiguredUserAuthFactor SoftwareToken = new("SOFTWARE_TOKEN");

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
