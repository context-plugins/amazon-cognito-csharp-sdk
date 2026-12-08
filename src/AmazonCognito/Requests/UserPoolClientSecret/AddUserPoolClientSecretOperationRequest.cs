using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolClientSecret;

/// <summary>
/// The inputs of the AddUserPoolClientSecret operation.
/// </summary>
public sealed record AddUserPoolClientSecretOperationRequest
{
    public required XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi XAmzTarget { get; init; }
}
