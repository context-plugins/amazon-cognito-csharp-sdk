using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminLinkProviderForUser operation.
/// </summary>
public sealed record AdminLinkProviderForUserOperationRequest
{
    public required XAmzTargetAdminLinkProviderForUser XAmzTarget { get; init; }
}
