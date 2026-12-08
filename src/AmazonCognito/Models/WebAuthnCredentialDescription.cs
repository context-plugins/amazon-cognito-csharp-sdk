using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record WebAuthnCredentialDescription
{
    /// <summary>
    /// The unique identifier of the passkey credential.
    /// </summary>
    [JsonPropertyName("CredentialId")]
    public required string CredentialId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An automatically-generated friendly name for the passkey credential.
    /// </summary>
    [JsonPropertyName("FriendlyCredentialName")]
    public required string FriendlyCredentialName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relying-party ID of the provider for the passkey credential.
    /// </summary>
    [JsonPropertyName("RelyingPartyId")]
    public required string RelyingPartyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The general category of the passkey authenticator. Can be a platform, or on-device authenticator like a built-in fingerprint scanner, or a cross-platform device that's not attached to the device like a Bluetooth security key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticatorAttachment")]
    public string? AuthenticatorAttachment { get; init; }

    /// <summary>
    /// Information about the transport methods of the passkey credential, for example USB or Bluetooth Low Energy.
    /// </summary>
    [JsonPropertyName("AuthenticatorTransports")]
    public required IReadOnlyList<string> AuthenticatorTransports
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebAuthnCredentialDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CredentialId.ValueEquals(other.CredentialId)
            && FriendlyCredentialName.ValueEquals(other.FriendlyCredentialName)
            && RelyingPartyId.ValueEquals(other.RelyingPartyId)
            && AuthenticatorAttachment.ValueEquals(other.AuthenticatorAttachment)
            && AuthenticatorTransports.ValueEquals(other.AuthenticatorTransports)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CredentialId);
        hash.AddValue(FriendlyCredentialName);
        hash.AddValue(RelyingPartyId);
        hash.AddValue(AuthenticatorAttachment);
        hash.AddValue(AuthenticatorTransports);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
