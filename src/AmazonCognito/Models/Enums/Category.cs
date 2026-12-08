using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The category that the image corresponds to in your managed login configuration. Managed login has asset categories for different types of logos, backgrounds, and icons.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed class Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category FaviconIco = new("FAVICON_ICO");

    public static readonly Category FaviconSvg = new("FAVICON_SVG");

    public static readonly Category EmailGraphic = new("EMAIL_GRAPHIC");

    public static readonly Category SmsGraphic = new("SMS_GRAPHIC");

    public static readonly Category AuthAppGraphic = new("AUTH_APP_GRAPHIC");

    public static readonly Category PasswordGraphic = new("PASSWORD_GRAPHIC");

    public static readonly Category PasskeyGraphic = new("PASSKEY_GRAPHIC");

    public static readonly Category PageHeaderLogo = new("PAGE_HEADER_LOGO");

    public static readonly Category PageHeaderBackground = new("PAGE_HEADER_BACKGROUND");

    public static readonly Category PageFooterLogo = new("PAGE_FOOTER_LOGO");

    public static readonly Category PageFooterBackground = new("PAGE_FOOTER_BACKGROUND");

    public static readonly Category PageBackground = new("PAGE_BACKGROUND");

    public static readonly Category FormBackground = new("FORM_BACKGROUND");

    public static readonly Category FormLogo = new("FORM_LOGO");

    public static readonly Category IdpButtonIcon = new("IDP_BUTTON_ICON");

    public TResult Match<TResult>(Func<TResult> onFaviconIco,
        Func<TResult> onFaviconSvg,
        Func<TResult> onEmailGraphic,
        Func<TResult> onSmsGraphic,
        Func<TResult> onAuthAppGraphic,
        Func<TResult> onPasswordGraphic,
        Func<TResult> onPasskeyGraphic,
        Func<TResult> onPageHeaderLogo,
        Func<TResult> onPageHeaderBackground,
        Func<TResult> onPageFooterLogo,
        Func<TResult> onPageFooterBackground,
        Func<TResult> onPageBackground,
        Func<TResult> onFormBackground,
        Func<TResult> onFormLogo,
        Func<TResult> onIdpButtonIcon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FaviconIco => onFaviconIco(),
            _ when this == FaviconSvg => onFaviconSvg(),
            _ when this == EmailGraphic => onEmailGraphic(),
            _ when this == SmsGraphic => onSmsGraphic(),
            _ when this == AuthAppGraphic => onAuthAppGraphic(),
            _ when this == PasswordGraphic => onPasswordGraphic(),
            _ when this == PasskeyGraphic => onPasskeyGraphic(),
            _ when this == PageHeaderLogo => onPageHeaderLogo(),
            _ when this == PageHeaderBackground => onPageHeaderBackground(),
            _ when this == PageFooterLogo => onPageFooterLogo(),
            _ when this == PageFooterBackground => onPageFooterBackground(),
            _ when this == PageBackground => onPageBackground(),
            _ when this == FormBackground => onFormBackground(),
            _ when this == FormLogo => onFormLogo(),
            _ when this == IdpButtonIcon => onIdpButtonIcon(),
            _ => otherwise(Value)
        };

    public void Match(Action onFaviconIco,
        Action onFaviconSvg,
        Action onEmailGraphic,
        Action onSmsGraphic,
        Action onAuthAppGraphic,
        Action onPasswordGraphic,
        Action onPasskeyGraphic,
        Action onPageHeaderLogo,
        Action onPageHeaderBackground,
        Action onPageFooterLogo,
        Action onPageFooterBackground,
        Action onPageBackground,
        Action onFormBackground,
        Action onFormLogo,
        Action onIdpButtonIcon,
        Action<string> otherwise)
    {
        if (this == FaviconIco) onFaviconIco();
        else if (this == FaviconSvg) onFaviconSvg();
        else if (this == EmailGraphic) onEmailGraphic();
        else if (this == SmsGraphic) onSmsGraphic();
        else if (this == AuthAppGraphic) onAuthAppGraphic();
        else if (this == PasswordGraphic) onPasswordGraphic();
        else if (this == PasskeyGraphic) onPasskeyGraphic();
        else if (this == PageHeaderLogo) onPageHeaderLogo();
        else if (this == PageHeaderBackground) onPageHeaderBackground();
        else if (this == PageFooterLogo) onPageFooterLogo();
        else if (this == PageFooterBackground) onPageFooterBackground();
        else if (this == PageBackground) onPageBackground();
        else if (this == FormBackground) onFormBackground();
        else if (this == FormLogo) onFormLogo();
        else if (this == IdpButtonIcon) onIdpButtonIcon();
        else otherwise(Value);
    }
}
