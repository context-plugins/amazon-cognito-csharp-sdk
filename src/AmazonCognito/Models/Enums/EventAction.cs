using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The action to take for the attempted account takeover action for the associated risk level. Valid values are as follows: BLOCK: Block the request. MFA_IF_CONFIGURED: Present an MFA challenge if possible. MFA is possible if the user pool has active MFA methods that the user can set up. For example, if the user pool only supports SMS message MFA but the user doesn't have a phone number attribute, MFA setup isn't possible. If MFA setup isn't possible, allow the request. MFA_REQUIRED: Present an MFA challenge if possible. Block the request if a user hasn't set up MFA. To sign in with required MFA,
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventAction>))]
public sealed class EventAction : OpenStringEnum<EventAction>
{
    private EventAction(string value) : base(value)
    {
    }

    public static readonly EventAction Block = new("BLOCK");

    public static readonly EventAction MfaIfConfigured = new("MFA_IF_CONFIGURED");

    public static readonly EventAction MfaRequired = new("MFA_REQUIRED");

    public static readonly EventAction NoAction = new("NO_ACTION");

    public TResult Match<TResult>(Func<TResult> onBlock,
        Func<TResult> onMfaIfConfigured,
        Func<TResult> onMfaRequired,
        Func<TResult> onNoAction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ when this == MfaIfConfigured => onMfaIfConfigured(),
            _ when this == MfaRequired => onMfaRequired(),
            _ when this == NoAction => onNoAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock,
        Action onMfaIfConfigured,
        Action onMfaRequired,
        Action onNoAction,
        Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else if (this == MfaIfConfigured) onMfaIfConfigured();
        else if (this == MfaRequired) onMfaRequired();
        else if (this == NoAction) onNoAction();
        else otherwise(Value);
    }
}
