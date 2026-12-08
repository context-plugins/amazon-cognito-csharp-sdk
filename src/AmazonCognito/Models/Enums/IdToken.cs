using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// A time unit for the value that you set in the IdTokenValidity parameter. The default IdTokenValidity time unit is hours. IdTokenValidity duration can range from five minutes to one day.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdToken>))]
public sealed class IdToken : OpenStringEnum<IdToken>
{
    private IdToken(string value) : base(value)
    {
    }

    public static readonly IdToken Seconds = new("seconds");

    public static readonly IdToken Minutes = new("minutes");

    public static readonly IdToken Hours = new("hours");

    public static readonly IdToken Days = new("days");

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
