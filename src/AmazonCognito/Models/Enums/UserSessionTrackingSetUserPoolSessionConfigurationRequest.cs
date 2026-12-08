using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Specifies whether Amazon Cognito tracks sessions for users in the user pool. Set this value to ENABLED to turn on server-side session tracking, or DISABLED to turn it off. When you set this value to DISABLED while the user pool remains active, existing client-level session configurations are retained but dormant, and are reactivated when you enable tracking again.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserSessionTrackingSetUserPoolSessionConfigurationRequest>))]
public sealed class UserSessionTrackingSetUserPoolSessionConfigurationRequest : OpenStringEnum<UserSessionTrackingSetUserPoolSessionConfigurationRequest>
{
    private UserSessionTrackingSetUserPoolSessionConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly UserSessionTrackingSetUserPoolSessionConfigurationRequest Enabled = new("ENABLED");

    public static readonly UserSessionTrackingSetUserPoolSessionConfigurationRequest Disabled = new("DISABLED");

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
