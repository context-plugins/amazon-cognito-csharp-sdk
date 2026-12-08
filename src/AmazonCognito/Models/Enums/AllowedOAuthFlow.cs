using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AllowedOAuthFlow>))]
public sealed class AllowedOAuthFlow : OpenStringEnum<AllowedOAuthFlow>
{
    private AllowedOAuthFlow(string value) : base(value)
    {
    }

    public static readonly AllowedOAuthFlow Code = new("code");

    public static readonly AllowedOAuthFlow Implicit = new("implicit");

    public static readonly AllowedOAuthFlow ClientCredentials = new("client_credentials");

    public TResult Match<TResult>(Func<TResult> onCode,
        Func<TResult> onImplicit,
        Func<TResult> onClientCredentials,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Code => onCode(),
            _ when this == Implicit => onImplicit(),
            _ when this == ClientCredentials => onClientCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onCode, Action onImplicit, Action onClientCredentials, Action<string> otherwise)
    {
        if (this == Code) onCode();
        else if (this == Implicit) onImplicit();
        else if (this == ClientCredentials) onClientCredentials();
        else otherwise(Value);
    }
}
