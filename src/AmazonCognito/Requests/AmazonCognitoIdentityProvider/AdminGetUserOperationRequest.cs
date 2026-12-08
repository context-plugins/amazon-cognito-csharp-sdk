using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminGetUser operation.
/// </summary>
public sealed record AdminGetUserOperationRequest
{
    public required XAmzTargetAdminGetUser XAmzTarget { get; init; }
}
