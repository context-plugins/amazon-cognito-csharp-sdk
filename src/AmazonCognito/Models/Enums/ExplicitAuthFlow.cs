using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ExplicitAuthFlow>))]
public sealed class ExplicitAuthFlow : OpenStringEnum<ExplicitAuthFlow>
{
    private ExplicitAuthFlow(string value) : base(value)
    {
    }

    public static readonly ExplicitAuthFlow AdminNoSrpAuth = new("ADMIN_NO_SRP_AUTH");

    public static readonly ExplicitAuthFlow CustomAuthFlowOnly = new("CUSTOM_AUTH_FLOW_ONLY");

    public static readonly ExplicitAuthFlow UserPasswordAuth = new("USER_PASSWORD_AUTH");

    public static readonly ExplicitAuthFlow AllowAdminUserPasswordAuth = new("ALLOW_ADMIN_USER_PASSWORD_AUTH");

    public static readonly ExplicitAuthFlow AllowCustomAuth = new("ALLOW_CUSTOM_AUTH");

    public static readonly ExplicitAuthFlow AllowUserPasswordAuth = new("ALLOW_USER_PASSWORD_AUTH");

    public static readonly ExplicitAuthFlow AllowUserSrpAuth = new("ALLOW_USER_SRP_AUTH");

    public static readonly ExplicitAuthFlow AllowRefreshTokenAuth = new("ALLOW_REFRESH_TOKEN_AUTH");

    public static readonly ExplicitAuthFlow AllowUserAuth = new("ALLOW_USER_AUTH");

    public TResult Match<TResult>(Func<TResult> onAdminNoSrpAuth,
        Func<TResult> onCustomAuthFlowOnly,
        Func<TResult> onUserPasswordAuth,
        Func<TResult> onAllowAdminUserPasswordAuth,
        Func<TResult> onAllowCustomAuth,
        Func<TResult> onAllowUserPasswordAuth,
        Func<TResult> onAllowUserSrpAuth,
        Func<TResult> onAllowRefreshTokenAuth,
        Func<TResult> onAllowUserAuth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AdminNoSrpAuth => onAdminNoSrpAuth(),
            _ when this == CustomAuthFlowOnly => onCustomAuthFlowOnly(),
            _ when this == UserPasswordAuth => onUserPasswordAuth(),
            _ when this == AllowAdminUserPasswordAuth => onAllowAdminUserPasswordAuth(),
            _ when this == AllowCustomAuth => onAllowCustomAuth(),
            _ when this == AllowUserPasswordAuth => onAllowUserPasswordAuth(),
            _ when this == AllowUserSrpAuth => onAllowUserSrpAuth(),
            _ when this == AllowRefreshTokenAuth => onAllowRefreshTokenAuth(),
            _ when this == AllowUserAuth => onAllowUserAuth(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdminNoSrpAuth,
        Action onCustomAuthFlowOnly,
        Action onUserPasswordAuth,
        Action onAllowAdminUserPasswordAuth,
        Action onAllowCustomAuth,
        Action onAllowUserPasswordAuth,
        Action onAllowUserSrpAuth,
        Action onAllowRefreshTokenAuth,
        Action onAllowUserAuth,
        Action<string> otherwise)
    {
        if (this == AdminNoSrpAuth) onAdminNoSrpAuth();
        else if (this == CustomAuthFlowOnly) onCustomAuthFlowOnly();
        else if (this == UserPasswordAuth) onUserPasswordAuth();
        else if (this == AllowAdminUserPasswordAuth) onAllowAdminUserPasswordAuth();
        else if (this == AllowCustomAuth) onAllowCustomAuth();
        else if (this == AllowUserPasswordAuth) onAllowUserPasswordAuth();
        else if (this == AllowUserSrpAuth) onAllowUserSrpAuth();
        else if (this == AllowRefreshTokenAuth) onAllowRefreshTokenAuth();
        else if (this == AllowUserAuth) onAllowUserAuth();
        else otherwise(Value);
    }
}
