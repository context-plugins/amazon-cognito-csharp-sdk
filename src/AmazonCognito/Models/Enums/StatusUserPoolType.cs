using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// This parameter is no longer used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUserPoolType>))]
public sealed class StatusUserPoolType : OpenStringEnum<StatusUserPoolType>
{
    private StatusUserPoolType(string value) : base(value)
    {
    }

    public static readonly StatusUserPoolType Enabled = new("Enabled");

    public static readonly StatusUserPoolType Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
