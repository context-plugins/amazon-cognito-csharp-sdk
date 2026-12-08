using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListUsers operation.
/// </summary>
public sealed record ListUsersOperationRequest
{
    public required XAmzTargetListUsers XAmzTarget { get; init; }
}
