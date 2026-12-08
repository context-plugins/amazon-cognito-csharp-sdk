using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The display-mode target of the asset: light, dark, or browser-adaptive. For example, Amazon Cognito displays a dark-mode image only when the browser or application is in dark mode, but displays a browser-adaptive file in all contexts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorMode>))]
public sealed class ColorMode : OpenStringEnum<ColorMode>
{
    private ColorMode(string value) : base(value)
    {
    }

    public static readonly ColorMode Light = new("LIGHT");

    public static readonly ColorMode Dark = new("DARK");

    public static readonly ColorMode Dynamic = new("DYNAMIC");

    public TResult Match<TResult>(Func<TResult> onLight,
        Func<TResult> onDark,
        Func<TResult> onDynamic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Light => onLight(),
            _ when this == Dark => onDark(),
            _ when this == Dynamic => onDynamic(),
            _ => otherwise(Value)
        };

    public void Match(Action onLight, Action onDark, Action onDynamic, Action<string> otherwise)
    {
        if (this == Light) onLight();
        else if (this == Dark) onDark();
        else if (this == Dynamic) onDynamic();
        else otherwise(Value);
    }
}
