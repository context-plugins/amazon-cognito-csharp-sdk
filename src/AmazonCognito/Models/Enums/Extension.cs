using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The file type of the image file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Extension>))]
public sealed class Extension : OpenStringEnum<Extension>
{
    private Extension(string value) : base(value)
    {
    }

    public static readonly Extension Ico = new("ICO");

    public static readonly Extension Jpeg = new("JPEG");

    public static readonly Extension Png = new("PNG");

    public static readonly Extension Svg = new("SVG");

    public static readonly Extension Webp = new("WEBP");

    public TResult Match<TResult>(Func<TResult> onIco,
        Func<TResult> onJpeg,
        Func<TResult> onPng,
        Func<TResult> onSvg,
        Func<TResult> onWebp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ico => onIco(),
            _ when this == Jpeg => onJpeg(),
            _ when this == Png => onPng(),
            _ when this == Svg => onSvg(),
            _ when this == Webp => onWebp(),
            _ => otherwise(Value)
        };

    public void Match(Action onIco, Action onJpeg, Action onPng, Action onSvg, Action onWebp, Action<string> otherwise)
    {
        if (this == Ico) onIco();
        else if (this == Jpeg) onJpeg();
        else if (this == Png) onPng();
        else if (this == Svg) onSvg();
        else if (this == Webp) onWebp();
        else otherwise(Value);
    }
}
