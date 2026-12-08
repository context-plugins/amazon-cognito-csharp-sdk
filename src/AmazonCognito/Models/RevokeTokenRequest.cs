using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record RevokeTokenRequest
{
    /// <summary>
    /// The refresh token that you want to revoke.
    /// </summary>
    [JsonPropertyName("Token")]
    public required string Token
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the app client where the token that you want to revoke was issued.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client secret of the requested app client, if the client has a secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// Specifies whether to also revoke the SSO session that is linked to the token session being revoked. NONE, the default, revokes only the token session that is associated with the refresh token. LINKED also revokes the parent SSO session that the token session came through; the other token sessions that came through that SSO session aren't revoked. LINKED has no effect when session tracking is disabled or when the token session has no parent SSO session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevokeAssociatedSessions")]
    public RevokeAssociatedSessions? RevokeAssociatedSessions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
