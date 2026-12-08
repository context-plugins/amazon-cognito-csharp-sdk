using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminAddUserToGroup operation.
/// </summary>
public sealed record AdminAddUserToGroupOperationRequest
{
    public required XAmzTargetAdminAddUserToGroup XAmzTarget { get; init; }
}
