using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The operating mode of threat protection in custom authentication with Custom authentication challenge Lambda triggers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomAuthMode>))]
public sealed class CustomAuthMode : OpenStringEnum<CustomAuthMode>
{
    private CustomAuthMode(string value) : base(value)
    {
    }

    public static readonly CustomAuthMode Audit = new("AUDIT");

    public static readonly CustomAuthMode Enforced = new("ENFORCED");

    public TResult Match<TResult>(Func<TResult> onAudit, Func<TResult> onEnforced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Audit => onAudit(),
            _ when this == Enforced => onEnforced(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudit, Action onEnforced, Action<string> otherwise)
    {
        if (this == Audit) onAudit();
        else if (this == Enforced) onEnforced();
        else otherwise(Value);
    }
}
