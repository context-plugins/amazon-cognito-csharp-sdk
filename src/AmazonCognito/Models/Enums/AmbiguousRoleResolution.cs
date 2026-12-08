using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// If you specify Token or Rules as the Type, AmbiguousRoleResolution is required. Specifies the action to be taken if either no rules match the claim value for the Rules type, or there is no cognito:preferred_role claim and there are multiple cognito:roles matches for the Token type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AmbiguousRoleResolution>))]
public sealed class AmbiguousRoleResolution : OpenStringEnum<AmbiguousRoleResolution>
{
    private AmbiguousRoleResolution(string value) : base(value)
    {
    }

    public static readonly AmbiguousRoleResolution AuthenticatedRole = new("AuthenticatedRole");

    public static readonly AmbiguousRoleResolution Deny = new("Deny");

    public TResult Match<TResult>(Func<TResult> onAuthenticatedRole,
        Func<TResult> onDeny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuthenticatedRole => onAuthenticatedRole(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthenticatedRole, Action onDeny, Action<string> otherwise)
    {
        if (this == AuthenticatedRole) onAuthenticatedRole();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
