using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateUserPoolDomain operation.
/// </summary>
public sealed record CreateUserPoolDomainOperationRequest
{
    public required XAmzTargetCreateUserPoolDomain XAmzTarget { get; init; }
}
