using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminUserGlobalSignOut operation.
/// </summary>
public sealed record AdminUserGlobalSignOutOperationRequest
{
    public required XAmzTargetAdminUserGlobalSignOut XAmzTarget { get; init; }
}
