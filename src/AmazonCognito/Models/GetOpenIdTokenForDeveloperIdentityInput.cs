using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record GetOpenIdTokenForDeveloperIdentityInput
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
    /// A unique identifier in the format REGION:GUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityId")]
    public string? IdentityId { get; init; }

    /// <summary>
    /// A set of optional name-value pairs that map provider names to provider tokens. Each name-value pair represents a user from a public provider or developer provider. If the user is from a developer provider, the name-value pair will follow the syntax "developer_provider_name": "developer_user_identifier". The developer provider is the "domain" by which Cognito will refer to your users; you provided this domain while creating/updating the identity pool. The developer user identifier is an identifier from your backend that uniquely identifies a user. When you create an identity pool, you can speci
    /// </summary>
    [JsonPropertyName("Logins")]
    public required IReadOnlyDictionary<string, string> Logins
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Use this operation to configure attribute mappings for custom providers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrincipalTags")]
    public IReadOnlyDictionary<string, string>? PrincipalTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The expiration time of the token, in seconds. You can specify a custom expiration time for the token so that you can cache it. If you don't provide an expiration time, the token is valid for 15 minutes. You can exchange the token with Amazon STS for temporary Amazon Web Services credentials, which are valid for a maximum of one hour. The maximum token duration you can set is 24 hours. You should take care in setting the expiration time for a token, as there are significant security implications: an attacker could use a leaked token to access your Amazon Web Services resources for the token's d
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenDuration")]
    public int? TokenDuration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetOpenIdTokenForDeveloperIdentityInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityPoolId.ValueEquals(other.IdentityPoolId)
            && IdentityId.ValueEquals(other.IdentityId)
            && Logins.ValueEquals(other.Logins)
            && PrincipalTags.ValueEquals(other.PrincipalTags)
            && TokenDuration.ValueEquals(other.TokenDuration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityPoolId);
        hash.AddValue(IdentityId);
        hash.AddValue(Logins);
        hash.AddValue(PrincipalTags);
        hash.AddValue(TokenDuration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
