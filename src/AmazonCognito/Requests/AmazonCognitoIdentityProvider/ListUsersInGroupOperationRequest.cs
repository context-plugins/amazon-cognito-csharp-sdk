using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListUsersInGroup operation.
/// </summary>
public sealed record ListUsersInGroupOperationRequest
{
    public required XAmzTargetListUsersInGroup XAmzTarget { get; init; }
}
