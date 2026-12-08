using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of issuer configuration. Determines the token issuing behavior for the user pool. ORIGINAL The original issuer configuration for user pools. The issuer URL is hosted in the user pool’s region and provides OIDC endpoints specific to that region. Original issuers have the format of https://cognito-idp.[region].amazonaws.com/[userPoolId] UPDATED Recommended for all user pools, including for multi-Region replication. Updated issuers host the same JWKS content in multiple regions, resulting in improved resilience and efficiency. Updated issuers have the format of https://issuer-cognito-idp
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi>))]
public sealed class TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi : OpenStringEnum<TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi>
{
    private TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi Original = new("ORIGINAL");

    public static readonly TypeAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi Updated = new("UPDATED");

    public TResult Match<TResult>(Func<TResult> onOriginal, Func<TResult> onUpdated, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Original => onOriginal(),
            _ when this == Updated => onUpdated(),
            _ => otherwise(Value)
        };

    public void Match(Action onOriginal, Action onUpdated, Action<string> otherwise)
    {
        if (this == Original) onOriginal();
        else if (this == Updated) onUpdated();
        else otherwise(Value);
    }
}
