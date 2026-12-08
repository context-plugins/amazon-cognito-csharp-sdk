using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Indicates whether session tracking is enabled for the user pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserSessionTracking>))]
public sealed class UserSessionTracking : OpenStringEnum<UserSessionTracking>
{
    private UserSessionTracking(string value) : base(value)
    {
    }

    public static readonly UserSessionTracking Enabled = new("ENABLED");

    public static readonly UserSessionTracking Disabled = new("DISABLED");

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
