using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The name of the challenge that you are responding to. Possible challenges include the following: All of the following challenges require USERNAME and, when the app client has a client secret, SECRET_HASH in the parameters. Include a DEVICE_KEY for device authentication. WEB_AUTHN: Respond to the challenge with the results of a successful authentication with a WebAuthn authenticator, or passkey, as CREDENTIAL. Examples of WebAuthn authenticators include biometric devices and security keys. PASSWORD: Respond with the user's password as PASSWORD. PASSWORD_SRP: Respond with the initial SRP secret
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChallengeNameAdminRespondToAuthChallengeRequest>))]
public sealed class ChallengeNameAdminRespondToAuthChallengeRequest : OpenStringEnum<ChallengeNameAdminRespondToAuthChallengeRequest>
{
    private ChallengeNameAdminRespondToAuthChallengeRequest(string value) : base(value)
    {
    }

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest SmsMfa = new("SMS_MFA");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest EmailOtp = new("EMAIL_OTP");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest SoftwareTokenMfa = new("SOFTWARE_TOKEN_MFA");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest SelectMfaType = new("SELECT_MFA_TYPE");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest MfaSetup = new("MFA_SETUP");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest PasswordVerifier = new("PASSWORD_VERIFIER");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest CustomChallenge = new("CUSTOM_CHALLENGE");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest SelectChallenge = new("SELECT_CHALLENGE");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest DeviceSrpAuth = new("DEVICE_SRP_AUTH");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest DevicePasswordVerifier = new(
        "DEVICE_PASSWORD_VERIFIER");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest AdminNoSrpAuth = new("ADMIN_NO_SRP_AUTH");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest NewPasswordRequired = new(
        "NEW_PASSWORD_REQUIRED");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest SmsOtp = new("SMS_OTP");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest Password = new("PASSWORD");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest WebAuthn = new("WEB_AUTHN");

    public static readonly ChallengeNameAdminRespondToAuthChallengeRequest PasswordSrp = new("PASSWORD_SRP");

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
