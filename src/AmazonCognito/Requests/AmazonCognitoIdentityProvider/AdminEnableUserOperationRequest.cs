using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminEnableUser operation.
/// </summary>
public sealed record AdminEnableUserOperationRequest
{
    public required XAmzTargetAdminEnableUser XAmzTarget { get; init; }
}
