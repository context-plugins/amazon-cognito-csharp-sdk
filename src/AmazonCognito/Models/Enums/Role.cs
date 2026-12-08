using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The role of the user pool replica that determines which API operations are enabled. PRIMARY The primary replica supports all end user and administrator operations. SECONDARY The secondary replica supports a limited set of end user and administrator operations. Generally, only administrator operations that set configurations specific to the replica, and only end-user operations that do not create or change attributes of a user are supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Role>))]
public sealed class Role : OpenStringEnum<Role>
{
    private Role(string value) : base(value)
    {
    }

    public static readonly Role Primary = new("PRIMARY");

    public static readonly Role Secondary = new("SECONDARY");

    public TResult Match<TResult>(Func<TResult> onPrimary,
        Func<TResult> onSecondary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Primary => onPrimary(),
            _ when this == Secondary => onSecondary(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrimary, Action onSecondary, Action<string> otherwise)
    {
        if (this == Primary) onPrimary();
        else if (this == Secondary) onSecondary();
        else otherwise(Value);
    }
}
