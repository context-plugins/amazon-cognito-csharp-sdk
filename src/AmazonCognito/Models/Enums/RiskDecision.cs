using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The action taken by adaptive authentication. If NoRisk, your user pool took no action. If AccountTakeover, your user pool applied the adaptive authentication automated response that you configured. If Block, your user pool prevented the attempt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RiskDecision>))]
public sealed class RiskDecision : OpenStringEnum<RiskDecision>
{
    private RiskDecision(string value) : base(value)
    {
    }

    public static readonly RiskDecision NoRisk = new("NoRisk");

    public static readonly RiskDecision AccountTakeover = new("AccountTakeover");

    public static readonly RiskDecision Block = new("Block");

    public TResult Match<TResult>(Func<TResult> onNoRisk,
        Func<TResult> onAccountTakeover,
        Func<TResult> onBlock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoRisk => onNoRisk(),
            _ when this == AccountTakeover => onAccountTakeover(),
            _ when this == Block => onBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoRisk, Action onAccountTakeover, Action onBlock, Action<string> otherwise)
    {
        if (this == NoRisk) onNoRisk();
        else if (this == AccountTakeover) onAccountTakeover();
        else if (this == Block) onBlock();
        else otherwise(Value);
    }
}
