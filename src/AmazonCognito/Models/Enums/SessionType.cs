using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of the session. Valid values are TOKEN and SSO.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionType>))]
public sealed class SessionType : OpenStringEnum<SessionType>
{
    private SessionType(string value) : base(value)
    {
    }

    public static readonly SessionType Token = new("TOKEN");

    public static readonly SessionType Sso = new("SSO");

    public TResult Match<TResult>(Func<TResult> onToken, Func<TResult> onSso, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Token => onToken(),
            _ when this == Sso => onSso(),
            _ => otherwise(Value)
        };

    public void Match(Action onToken, Action onSso, Action<string> otherwise)
    {
        if (this == Token) onToken();
        else if (this == Sso) onSso();
        else otherwise(Value);
    }
}
