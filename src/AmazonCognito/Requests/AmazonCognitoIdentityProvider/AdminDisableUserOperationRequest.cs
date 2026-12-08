using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminDisableUser operation.
/// </summary>
public sealed record AdminDisableUserOperationRequest
{
    public required XAmzTargetAdminDisableUser XAmzTarget { get; init; }
}
