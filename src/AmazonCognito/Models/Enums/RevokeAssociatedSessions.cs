using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Specifies whether to also revoke the SSO session that is linked to the token session being revoked. NONE, the default, revokes only the token session that is associated with the refresh token. LINKED also revokes the parent SSO session that the token session came through; the other token sessions that came through that SSO session aren't revoked. LINKED has no effect when session tracking is disabled or when the token session has no parent SSO session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RevokeAssociatedSessions>))]
public sealed class RevokeAssociatedSessions : OpenStringEnum<RevokeAssociatedSessions>
{
    private RevokeAssociatedSessions(string value) : base(value)
    {
    }

    public static readonly RevokeAssociatedSessions None = new("NONE");

    public static readonly RevokeAssociatedSessions Linked = new("LINKED");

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
