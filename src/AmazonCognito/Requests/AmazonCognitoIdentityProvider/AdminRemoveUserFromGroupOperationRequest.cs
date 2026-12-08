using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminRemoveUserFromGroup operation.
/// </summary>
public sealed record AdminRemoveUserFromGroupOperationRequest
{
    public required XAmzTargetAdminRemoveUserFromGroup XAmzTarget { get; init; }
}
