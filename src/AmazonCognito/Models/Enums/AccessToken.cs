using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// A time unit for the value that you set in the AccessTokenValidity parameter. The default AccessTokenValidity time unit is hours. AccessTokenValidity duration can range from five minutes to one day.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessToken>))]
public sealed class AccessToken : OpenStringEnum<AccessToken>
{
    private AccessToken(string value) : base(value)
    {
    }

    public static readonly AccessToken Seconds = new("seconds");

    public static readonly AccessToken Minutes = new("minutes");

    public static readonly AccessToken Hours = new("hours");

    public static readonly AccessToken Days = new("days");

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
