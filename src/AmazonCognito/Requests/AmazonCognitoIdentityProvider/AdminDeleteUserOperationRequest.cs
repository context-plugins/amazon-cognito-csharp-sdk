using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminDeleteUser operation.
/// </summary>
public sealed record AdminDeleteUserOperationRequest
{
    public required XAmzTargetAdminDeleteUser XAmzTarget { get; init; }
}
