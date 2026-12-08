using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of the provider, for example SAML. Amazon Cognito supports SAML 2.0, OIDC, and social IdPs. User pools list supported social IdPs by name in this response parameter: Facebook, Google, Login with Amazon, and Sign in with Apple.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProviderTypeProviderDescription>))]
public sealed class ProviderTypeProviderDescription : OpenStringEnum<ProviderTypeProviderDescription>
{
    private ProviderTypeProviderDescription(string value) : base(value)
    {
    }

    public static readonly ProviderTypeProviderDescription Saml = new("SAML");

    public static readonly ProviderTypeProviderDescription Facebook = new("Facebook");

    public static readonly ProviderTypeProviderDescription Google = new("Google");

    public static readonly ProviderTypeProviderDescription LoginWithAmazon = new("LoginWithAmazon");

    public static readonly ProviderTypeProviderDescription SignInWithApple = new("SignInWithApple");

    public static readonly ProviderTypeProviderDescription Oidc = new("OIDC");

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
