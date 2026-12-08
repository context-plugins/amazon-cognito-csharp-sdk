using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record IdentityProviderType
{
    /// <summary>
    /// The ID of the user pool associated with the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolId")]
    public string? UserPoolId { get; init; }

    /// <summary>
    /// A friendly name for the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderName")]
    public string? ProviderName { get; init; }

    /// <summary>
    /// The type of IdP. Either SAML, OIDC, or a named social identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderType")]
    public ProviderTypeIdentityProviderType? ProviderType { get; init; }

    /// <summary>
    /// The scopes, URLs, and identifiers for your external identity provider. The following examples describe the provider detail keys for each IdP type. These values and their schema are subject to change. Social IdP authorize_scopes values must match the values listed here. OpenID Connect (OIDC) Amazon Cognito accepts the following elements when it can't discover endpoint URLs from oidc_issuer: attributes_url, authorize_url, jwks_uri, token_url. Create or update request: "ProviderDetails": { "attributes_request_method": "GET", "attributes_url": "https://auth.example.com/userInfo", "authorize_scopes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderDetails")]
    public IReadOnlyDictionary<string, string>? ProviderDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A mapping of IdP attributes to standard and custom user pool attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeMapping")]
    public IReadOnlyDictionary<string, string>? AttributeMapping
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of IdP identifiers. IdP identifiers are strings that represent friendly names or domain names of IdPs, for example MyIdP or auth.example.com. You can choose to route user authorization requests to the right IdP with either IdP identifiers or IdP names. For more information, see identity_provider and idp_identifier at Authorize endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdpIdentifiers")]
    public IReadOnlyList<string>? IdpIdentifiers { get; init; }

    /// <summary>
    /// A mapping between the authentication context class reference (ACR) levels of your user pool and the ACR values of the external OpenID Connect (OIDC) identity provider (IdP), so that your application gets a consistent step-up experience regardless of which IdP authenticated the user. The map is keyed by level, from Level1 through Level4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcrMapping")]
    public IReadOnlyDictionary<string, string>? AcrMapping
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdentityProviderType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolId.ValueEquals(other.UserPoolId)
            && ProviderName.ValueEquals(other.ProviderName)
            && ProviderType.ValueEquals(other.ProviderType)
            && ProviderDetails.ValueEquals(other.ProviderDetails)
            && AttributeMapping.ValueEquals(other.AttributeMapping)
            && IdpIdentifiers.ValueEquals(other.IdpIdentifiers)
            && AcrMapping.ValueEquals(other.AcrMapping)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && CreationDate.ValueEquals(other.CreationDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserPoolId);
        hash.AddValue(ProviderName);
        hash.AddValue(ProviderType);
        hash.AddValue(ProviderDetails);
        hash.AddValue(AttributeMapping);
        hash.AddValue(IdpIdentifiers);
        hash.AddValue(AcrMapping);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(CreationDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
