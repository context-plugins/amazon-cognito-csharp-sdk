using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteUserPoolDomain operation.
/// </summary>
public sealed record DeleteUserPoolDomainOperationRequest
{
    public required XAmzTargetDeleteUserPoolDomain XAmzTarget { get; init; }
}
