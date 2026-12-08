using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AddCustomAttributes operation.
/// </summary>
public sealed record AddCustomAttributesOperationRequest
{
    public required XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi XAmzTarget { get; init; }
}
