using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The user pool feature plan, or tier. This parameter determines the eligibility of the user pool for features like managed login, access-token customization, and threat protection. Defaults to ESSENTIALS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserPoolTier>))]
public sealed class UserPoolTier : OpenStringEnum<UserPoolTier>
{
    private UserPoolTier(string value) : base(value)
    {
    }

    public static readonly UserPoolTier Lite = new("LITE");

    public static readonly UserPoolTier Essentials = new("ESSENTIALS");

    public static readonly UserPoolTier Plus = new("PLUS");

    public TResult Match<TResult>(Func<TResult> onLite,
        Func<TResult> onEssentials,
        Func<TResult> onPlus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lite => onLite(),
            _ when this == Essentials => onEssentials(),
            _ when this == Plus => onPlus(),
            _ => otherwise(Value)
        };

    public void Match(Action onLite, Action onEssentials, Action onPlus, Action<string> otherwise)
    {
        if (this == Lite) onLite();
        else if (this == Essentials) onEssentials();
        else if (this == Plus) onPlus();
        else otherwise(Value);
    }
}
