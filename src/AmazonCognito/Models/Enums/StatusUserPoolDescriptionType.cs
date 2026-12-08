using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The user pool status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUserPoolDescriptionType>))]
public sealed class StatusUserPoolDescriptionType : OpenStringEnum<StatusUserPoolDescriptionType>
{
    private StatusUserPoolDescriptionType(string value) : base(value)
    {
    }

    public static readonly StatusUserPoolDescriptionType Enabled = new("Enabled");

    public static readonly StatusUserPoolDescriptionType Disabled = new("Disabled");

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
