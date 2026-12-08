using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// A time unit for the value that you set in the RefreshTokenValidity parameter. The default RefreshTokenValidity time unit is days. RefreshTokenValidity duration can range from 60 minutes to 10 years.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RefreshToken>))]
public sealed class RefreshToken : OpenStringEnum<RefreshToken>
{
    private RefreshToken(string value) : base(value)
    {
    }

    public static readonly RefreshToken Seconds = new("seconds");

    public static readonly RefreshToken Minutes = new("minutes");

    public static readonly RefreshToken Hours = new("hours");

    public static readonly RefreshToken Days = new("days");

    public TResult Match<TResult>(Func<TResult> onSeconds,
        Func<TResult> onMinutes,
        Func<TResult> onHours,
        Func<TResult> onDays,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds => onSeconds(),
            _ when this == Minutes => onMinutes(),
            _ when this == Hours => onHours(),
            _ when this == Days => onDays(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds, Action onMinutes, Action onHours, Action onDays, Action<string> otherwise)
    {
        if (this == Seconds) onSeconds();
        else if (this == Minutes) onMinutes();
        else if (this == Hours) onHours();
        else if (this == Days) onDays();
        else otherwise(Value);
    }
}
