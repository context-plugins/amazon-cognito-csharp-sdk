using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The match condition that specifies how closely the claim value in the IdP token must match Value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatchType>))]
public sealed class MatchType : OpenStringEnum<MatchType>
{
    private MatchType(string value) : base(value)
    {
    }

    public static readonly MatchType EqualsMember = new("Equals");

    public static readonly MatchType Contains = new("Contains");

    public static readonly MatchType StartsWith = new("StartsWith");

    public static readonly MatchType NotEqual = new("NotEqual");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onContains,
        Func<TResult> onStartsWith,
        Func<TResult> onNotEqual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == Contains => onContains(),
            _ when this == StartsWith => onStartsWith(),
            _ when this == NotEqual => onNotEqual(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember,
        Action onContains,
        Action onStartsWith,
        Action onNotEqual,
        Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == Contains) onContains();
        else if (this == StartsWith) onStartsWith();
        else if (this == NotEqual) onNotEqual();
        else otherwise(Value);
    }
}
