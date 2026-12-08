using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// When ENABLED, suppresses messages that might indicate a valid user exists when someone attempts sign-in. This parameters sets your preference for the errors and responses that you want Amazon Cognito APIs to return during authentication, account confirmation, and password recovery when the user doesn't exist in the user pool. When set to ENABLED and the user doesn't exist, authentication returns an error indicating either the username or password was incorrect. Account confirmation and password recovery return a response indicating a code was sent to a simulated destination. When set to LEGACY
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreventUserExistenceErrors>))]
public sealed class PreventUserExistenceErrors : OpenStringEnum<PreventUserExistenceErrors>
{
    private PreventUserExistenceErrors(string value) : base(value)
    {
    }

    public static readonly PreventUserExistenceErrors Legacy = new("LEGACY");

    public static readonly PreventUserExistenceErrors Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onLegacy, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Legacy => onLegacy(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onLegacy, Action onEnabled, Action<string> otherwise)
    {
        if (this == Legacy) onLegacy();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
