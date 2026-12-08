using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateUserPoolDomain operation.
/// </summary>
public sealed record UpdateUserPoolDomainOperationRequest
{
    public required XAmzTargetUpdateUserPoolDomain XAmzTarget { get; init; }
}
