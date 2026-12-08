using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The role mapping type. Token will use cognito:roles and cognito:preferred_role claims from the Cognito identity provider token to map groups to roles. Rules will attempt to match claims from the token to map to a role.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Token = new("Token");

    public static readonly TypeEnum Rules = new("Rules");

    public TResult Match<TResult>(Func<TResult> onToken, Func<TResult> onRules, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Token => onToken(),
            _ when this == Rules => onRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onToken, Action onRules, Action<string> otherwise)
    {
        if (this == Token) onToken();
        else if (this == Rules) onRules();
        else otherwise(Value);
    }
}
