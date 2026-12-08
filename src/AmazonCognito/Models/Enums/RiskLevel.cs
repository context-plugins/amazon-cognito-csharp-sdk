using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The risk level that adaptive authentication assessed for the authentication event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RiskLevel>))]
public sealed class RiskLevel : OpenStringEnum<RiskLevel>
{
    private RiskLevel(string value) : base(value)
    {
    }

    public static readonly RiskLevel Low = new("Low");

    public static readonly RiskLevel Medium = new("Medium");

    public static readonly RiskLevel High = new("High");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
