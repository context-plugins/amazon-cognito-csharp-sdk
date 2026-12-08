using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The authentication flow that you want to initiate. Each AuthFlow has linked AuthParameters that you must submit. The following are some example flows. USER_AUTH The entry point for choice-based authentication with passwords, one-time passwords, and WebAuthn authenticators. Request a preferred authentication type or review available authentication types. From the offered authentication types, select one in a challenge response and then authenticate with that method in an additional challenge response. To activate this setting, your user pool must be in the Essentials tier or higher. USER_SRP_AU
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthFlow>))]
public sealed class AuthFlow : OpenStringEnum<AuthFlow>
{
    private AuthFlow(string value) : base(value)
    {
    }

    public static readonly AuthFlow UserSrpAuth = new("USER_SRP_AUTH");

    public static readonly AuthFlow RefreshTokenAuth = new("REFRESH_TOKEN_AUTH");

    public static readonly AuthFlow RefreshToken = new("REFRESH_TOKEN");

    public static readonly AuthFlow CustomAuth = new("CUSTOM_AUTH");

    public static readonly AuthFlow AdminNoSrpAuth = new("ADMIN_NO_SRP_AUTH");

    public static readonly AuthFlow UserPasswordAuth = new("USER_PASSWORD_AUTH");

    public static readonly AuthFlow AdminUserPasswordAuth = new("ADMIN_USER_PASSWORD_AUTH");

    public static readonly AuthFlow UserAuth = new("USER_AUTH");

    public TResult Match<TResult>(Func<TResult> onUserSrpAuth,
        Func<TResult> onRefreshTokenAuth,
        Func<TResult> onRefreshToken,
        Func<TResult> onCustomAuth,
        Func<TResult> onAdminNoSrpAuth,
        Func<TResult> onUserPasswordAuth,
        Func<TResult> onAdminUserPasswordAuth,
        Func<TResult> onUserAuth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserSrpAuth => onUserSrpAuth(),
            _ when this == RefreshTokenAuth => onRefreshTokenAuth(),
            _ when this == RefreshToken => onRefreshToken(),
            _ when this == CustomAuth => onCustomAuth(),
            _ when this == AdminNoSrpAuth => onAdminNoSrpAuth(),
            _ when this == UserPasswordAuth => onUserPasswordAuth(),
            _ when this == AdminUserPasswordAuth => onAdminUserPasswordAuth(),
            _ when this == UserAuth => onUserAuth(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserSrpAuth,
        Action onRefreshTokenAuth,
        Action onRefreshToken,
        Action onCustomAuth,
        Action onAdminNoSrpAuth,
        Action onUserPasswordAuth,
        Action onAdminUserPasswordAuth,
        Action onUserAuth,
        Action<string> otherwise)
    {
        if (this == UserSrpAuth) onUserSrpAuth();
        else if (this == RefreshTokenAuth) onRefreshTokenAuth();
        else if (this == RefreshToken) onRefreshToken();
        else if (this == CustomAuth) onCustomAuth();
        else if (this == AdminNoSrpAuth) onAdminNoSrpAuth();
        else if (this == UserPasswordAuth) onUserPasswordAuth();
        else if (this == AdminUserPasswordAuth) onAdminUserPasswordAuth();
        else if (this == UserAuth) onUserAuth();
        else otherwise(Value);
    }
}
