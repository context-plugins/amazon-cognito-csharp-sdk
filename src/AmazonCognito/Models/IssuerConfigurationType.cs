using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record IssuerConfigurationType
{
    /// <summary>
    /// The type of issuer configuration. Determines the token issuing behavior for the user pool. ORIGINAL The original issuer configuration for user pools. The issuer URL is hosted in the user pool’s region and provides OIDC endpoints specific to that region. Original issuers have the format of https://cognito-idp.[region].amazonaws.com/[userPoolId] UPDATED Recommended for all user pools, including for multi-Region replication. Updated issuers host the same JWKS content in multiple regions, resulting in improved resilience and efficiency. Updated issuers have the format of https://issuer-cognito-idp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
