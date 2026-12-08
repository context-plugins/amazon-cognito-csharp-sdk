using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminDisableProviderForUser operation.
/// </summary>
public sealed record AdminDisableProviderForUserOperationRequest
{
    public required XAmzTargetAdminDisableProviderForUser XAmzTarget { get; init; }
}
