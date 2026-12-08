using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record IdentityPool
{
    /// <summary>
    /// An identity pool ID in the format REGION:GUID.
    /// </summary>
    [JsonPropertyName("IdentityPoolId")]
    public required string IdentityPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that you provide.
    /// </summary>
    [JsonPropertyName("IdentityPoolName")]
    public required string IdentityPoolName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE if the identity pool supports unauthenticated logins.
    /// </summary>
    [JsonPropertyName("AllowUnauthenticatedIdentities")]
    public required bool AllowUnauthenticatedIdentities { get; init; }

    /// <summary>
    /// Enables or disables the Basic (Classic) authentication flow. For more information, see Identity Pools (Federated Identities) Authentication Flow in the Amazon Cognito Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowClassicFlow")]
    public bool? AllowClassicFlow { get; init; }

    /// <summary>
    /// Optional key:value pairs mapping provider names to provider app IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedLoginProviders")]
    public IReadOnlyDictionary<string, string>? SupportedLoginProviders
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The "domain" by which Cognito will refer to your users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeveloperProviderName")]
    public string? DeveloperProviderName { get; init; }

    /// <summary>
    /// The ARNs of the OpenID Connect providers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenIdConnectProviderARNs")]
    public IReadOnlyList<string>? OpenIdConnectProviderArNs { get; init; }

    /// <summary>
    /// A list representing an Amazon Cognito user pool and its client ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoIdentityProviders")]
    public IReadOnlyList<CognitoIdentityProvider>? CognitoIdentityProviders { get; init; }

    /// <summary>
    /// An array of Amazon Resource Names (ARNs) of the SAML provider for your identity pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SamlProviderARNs")]
    public IReadOnlyList<string>? SamlProviderArNs { get; init; }

    /// <summary>
    /// The tags that are assigned to the identity pool. A tag is a label that you can apply to identity pools to categorize and manage them in different ways, such as by purpose, owner, environment, or other criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityPoolTags")]
    public IReadOnlyDictionary<string, string>? IdentityPoolTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdentityPool? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityPoolId.ValueEquals(other.IdentityPoolId)
            && IdentityPoolName.ValueEquals(other.IdentityPoolName)
            && AllowUnauthenticatedIdentities.ValueEquals(other.AllowUnauthenticatedIdentities)
            && AllowClassicFlow.ValueEquals(other.AllowClassicFlow)
            && SupportedLoginProviders.ValueEquals(other.SupportedLoginProviders)
            && DeveloperProviderName.ValueEquals(other.DeveloperProviderName)
            && OpenIdConnectProviderArNs.ValueEquals(other.OpenIdConnectProviderArNs)
            && CognitoIdentityProviders.ValueEquals(other.CognitoIdentityProviders)
            && SamlProviderArNs.ValueEquals(other.SamlProviderArNs)
            && IdentityPoolTags.ValueEquals(other.IdentityPoolTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityPoolId);
        hash.AddValue(IdentityPoolName);
        hash.AddValue(AllowUnauthenticatedIdentities);
        hash.AddValue(AllowClassicFlow);
        hash.AddValue(SupportedLoginProviders);
        hash.AddValue(DeveloperProviderName);
        hash.AddValue(OpenIdConnectProviderArNs);
        hash.AddValue(CognitoIdentityProviders);
        hash.AddValue(SamlProviderArNs);
        hash.AddValue(IdentityPoolTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
