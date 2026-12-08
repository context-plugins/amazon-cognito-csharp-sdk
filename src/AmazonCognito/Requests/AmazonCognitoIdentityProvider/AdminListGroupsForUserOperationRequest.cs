using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminListGroupsForUser operation.
/// </summary>
public sealed record AdminListGroupsForUserOperationRequest
{
    public required XAmzTargetAdminListGroupsForUser XAmzTarget { get; init; }
}
