using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The operating mode of threat protection for standard authentication types in your user pool, including username-password and secure remote password (SRP) authentication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdvancedSecurityMode>))]
public sealed class AdvancedSecurityMode : OpenStringEnum<AdvancedSecurityMode>
{
    private AdvancedSecurityMode(string value) : base(value)
    {
    }

    public static readonly AdvancedSecurityMode Off = new("OFF");

    public static readonly AdvancedSecurityMode Audit = new("AUDIT");

    public static readonly AdvancedSecurityMode Enforced = new("ENFORCED");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onAudit,
        Func<TResult> onEnforced,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Audit => onAudit(),
            _ when this == Enforced => onEnforced(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onAudit, Action onEnforced, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Audit) onAudit();
        else if (this == Enforced) onEnforced();
        else otherwise(Value);
    }
}
