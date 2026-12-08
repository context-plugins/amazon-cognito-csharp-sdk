using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of IdP. Either SAML, OIDC, or a named social identity provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProviderTypeIdentityProviderType>))]
public sealed class ProviderTypeIdentityProviderType : OpenStringEnum<ProviderTypeIdentityProviderType>
{
    private ProviderTypeIdentityProviderType(string value) : base(value)
    {
    }

    public static readonly ProviderTypeIdentityProviderType Saml = new("SAML");

    public static readonly ProviderTypeIdentityProviderType Facebook = new("Facebook");

    public static readonly ProviderTypeIdentityProviderType Google = new("Google");

    public static readonly ProviderTypeIdentityProviderType LoginWithAmazon = new("LoginWithAmazon");

    public static readonly ProviderTypeIdentityProviderType SignInWithApple = new("SignInWithApple");

    public static readonly ProviderTypeIdentityProviderType Oidc = new("OIDC");

    public TResult Match<TResult>(Func<TResult> onSaml,
        Func<TResult> onFacebook,
        Func<TResult> onGoogle,
        Func<TResult> onLoginWithAmazon,
        Func<TResult> onSignInWithApple,
        Func<TResult> onOidc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saml => onSaml(),
            _ when this == Facebook => onFacebook(),
            _ when this == Google => onGoogle(),
            _ when this == LoginWithAmazon => onLoginWithAmazon(),
            _ when this == SignInWithApple => onSignInWithApple(),
            _ when this == Oidc => onOidc(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaml,
        Action onFacebook,
        Action onGoogle,
        Action onLoginWithAmazon,
        Action onSignInWithApple,
        Action onOidc,
        Action<string> otherwise)
    {
        if (this == Saml) onSaml();
        else if (this == Facebook) onFacebook();
        else if (this == Google) onGoogle();
        else if (this == LoginWithAmazon) onLoginWithAmazon();
        else if (this == SignInWithApple) onSignInWithApple();
        else if (this == Oidc) onOidc();
        else otherwise(Value);
    }
}
