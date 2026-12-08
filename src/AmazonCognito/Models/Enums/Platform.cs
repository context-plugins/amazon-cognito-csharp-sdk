using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The SNS platform type (e.g. GCM, SDM, APNS, APNS_SANDBOX).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Platform>))]
public sealed class Platform : OpenStringEnum<Platform>
{
    private Platform(string value) : base(value)
    {
    }

    public static readonly Platform Apns = new("APNS");

    public static readonly Platform ApnsSandbox = new("APNS_SANDBOX");

    public static readonly Platform Gcm = new("GCM");

    public static readonly Platform Adm = new("ADM");

    public TResult Match<TResult>(Func<TResult> onApns,
        Func<TResult> onApnsSandbox,
        Func<TResult> onGcm,
        Func<TResult> onAdm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Apns => onApns(),
            _ when this == ApnsSandbox => onApnsSandbox(),
            _ when this == Gcm => onGcm(),
            _ when this == Adm => onAdm(),
            _ => otherwise(Value)
        };

    public void Match(Action onApns, Action onApnsSandbox, Action onGcm, Action onAdm, Action<string> otherwise)
    {
        if (this == Apns) onApns();
        else if (this == ApnsSandbox) onApnsSandbox();
        else if (this == Gcm) onGcm();
        else if (this == Adm) onAdm();
        else otherwise(Value);
    }
}
