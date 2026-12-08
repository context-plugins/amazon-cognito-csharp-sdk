using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AvailableChallenge>))]
public sealed class AvailableChallenge : OpenStringEnum<AvailableChallenge>
{
    private AvailableChallenge(string value) : base(value)
    {
    }

    public static readonly AvailableChallenge SmsMfa = new("SMS_MFA");

    public static readonly AvailableChallenge EmailOtp = new("EMAIL_OTP");

    public static readonly AvailableChallenge SoftwareTokenMfa = new("SOFTWARE_TOKEN_MFA");

    public static readonly AvailableChallenge SelectMfaType = new("SELECT_MFA_TYPE");

    public static readonly AvailableChallenge MfaSetup = new("MFA_SETUP");

    public static readonly AvailableChallenge PasswordVerifier = new("PASSWORD_VERIFIER");

    public static readonly AvailableChallenge CustomChallenge = new("CUSTOM_CHALLENGE");

    public static readonly AvailableChallenge SelectChallenge = new("SELECT_CHALLENGE");

    public static readonly AvailableChallenge DeviceSrpAuth = new("DEVICE_SRP_AUTH");

    public static readonly AvailableChallenge DevicePasswordVerifier = new("DEVICE_PASSWORD_VERIFIER");

    public static readonly AvailableChallenge AdminNoSrpAuth = new("ADMIN_NO_SRP_AUTH");

    public static readonly AvailableChallenge NewPasswordRequired = new("NEW_PASSWORD_REQUIRED");

    public static readonly AvailableChallenge SmsOtp = new("SMS_OTP");

    public static readonly AvailableChallenge Password = new("PASSWORD");

    public static readonly AvailableChallenge WebAuthn = new("WEB_AUTHN");

    public static readonly AvailableChallenge PasswordSrp = new("PASSWORD_SRP");

    public TResult Match<TResult>(Func<TResult> onSmsMfa,
        Func<TResult> onEmailOtp,
        Func<TResult> onSoftwareTokenMfa,
        Func<TResult> onSelectMfaType,
        Func<TResult> onMfaSetup,
        Func<TResult> onPasswordVerifier,
        Func<TResult> onCustomChallenge,
        Func<TResult> onSelectChallenge,
        Func<TResult> onDeviceSrpAuth,
        Func<TResult> onDevicePasswordVerifier,
        Func<TResult> onAdminNoSrpAuth,
        Func<TResult> onNewPasswordRequired,
        Func<TResult> onSmsOtp,
        Func<TResult> onPassword,
        Func<TResult> onWebAuthn,
        Func<TResult> onPasswordSrp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SmsMfa => onSmsMfa(),
            _ when this == EmailOtp => onEmailOtp(),
            _ when this == SoftwareTokenMfa => onSoftwareTokenMfa(),
            _ when this == SelectMfaType => onSelectMfaType(),
            _ when this == MfaSetup => onMfaSetup(),
            _ when this == PasswordVerifier => onPasswordVerifier(),
            _ when this == CustomChallenge => onCustomChallenge(),
            _ when this == SelectChallenge => onSelectChallenge(),
            _ when this == DeviceSrpAuth => onDeviceSrpAuth(),
            _ when this == DevicePasswordVerifier => onDevicePasswordVerifier(),
            _ when this == AdminNoSrpAuth => onAdminNoSrpAuth(),
            _ when this == NewPasswordRequired => onNewPasswordRequired(),
            _ when this == SmsOtp => onSmsOtp(),
            _ when this == Password => onPassword(),
            _ when this == WebAuthn => onWebAuthn(),
            _ when this == PasswordSrp => onPasswordSrp(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmsMfa,
        Action onEmailOtp,
        Action onSoftwareTokenMfa,
        Action onSelectMfaType,
        Action onMfaSetup,
        Action onPasswordVerifier,
        Action onCustomChallenge,
        Action onSelectChallenge,
        Action onDeviceSrpAuth,
        Action onDevicePasswordVerifier,
        Action onAdminNoSrpAuth,
        Action onNewPasswordRequired,
        Action onSmsOtp,
        Action onPassword,
        Action onWebAuthn,
        Action onPasswordSrp,
        Action<string> otherwise)
    {
        if (this == SmsMfa) onSmsMfa();
        else if (this == EmailOtp) onEmailOtp();
        else if (this == SoftwareTokenMfa) onSoftwareTokenMfa();
        else if (this == SelectMfaType) onSelectMfaType();
        else if (this == MfaSetup) onMfaSetup();
        else if (this == PasswordVerifier) onPasswordVerifier();
        else if (this == CustomChallenge) onCustomChallenge();
        else if (this == SelectChallenge) onSelectChallenge();
        else if (this == DeviceSrpAuth) onDeviceSrpAuth();
        else if (this == DevicePasswordVerifier) onDevicePasswordVerifier();
        else if (this == AdminNoSrpAuth) onAdminNoSrpAuth();
        else if (this == NewPasswordRequired) onNewPasswordRequired();
        else if (this == SmsOtp) onSmsOtp();
        else if (this == Password) onPassword();
        else if (this == WebAuthn) onWebAuthn();
        else if (this == PasswordSrp) onPasswordSrp();
        else otherwise(Value);
    }
}
