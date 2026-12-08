using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The session tracking setting that was applied to the user pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserSessionTrackingSetUserPoolSessionConfigurationResponse>))]
public sealed class UserSessionTrackingSetUserPoolSessionConfigurationResponse : OpenStringEnum<UserSessionTrackingSetUserPoolSessionConfigurationResponse>
{
    private UserSessionTrackingSetUserPoolSessionConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly UserSessionTrackingSetUserPoolSessionConfigurationResponse Enabled = new("ENABLED");

    public static readonly UserSessionTrackingSetUserPoolSessionConfigurationResponse Disabled = new("DISABLED");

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
