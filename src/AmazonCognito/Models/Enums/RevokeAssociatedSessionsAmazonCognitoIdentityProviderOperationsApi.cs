using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Specifies whether to also revoke the sessions that are linked to the targeted session. NONE, the default, revokes only the targeted session. LINKED also revokes the directly linked session or sessions, interpreted relative to the type of the targeted session: revoking a token session also revokes the parent SSO session it came through, and revoking an SSO session also revokes the token sessions that came through it. The set of linked sessions is eventually consistent, so associated sessions are typically revoked within a few seconds.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RevokeAssociatedSessionsAmazonCognitoIdentityProviderOperationsApi>))]
public sealed class RevokeAssociatedSessionsAmazonCognitoIdentityProviderOperationsApi : OpenStringEnum<RevokeAssociatedSessionsAmazonCognitoIdentityProviderOperationsApi>
{
    private RevokeAssociatedSessionsAmazonCognitoIdentityProviderOperationsApi(string value) : base(value)
    {
    }

    public static readonly RevokeAssociatedSessionsAmazonCognitoIdentityProviderOperationsApi None = new("NONE");

    public static readonly RevokeAssociatedSessionsAmazonCognitoIdentityProviderOperationsApi Linked = new("LINKED");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onLinked, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Linked => onLinked(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onLinked, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Linked) onLinked();
        else otherwise(Value);
    }
}
