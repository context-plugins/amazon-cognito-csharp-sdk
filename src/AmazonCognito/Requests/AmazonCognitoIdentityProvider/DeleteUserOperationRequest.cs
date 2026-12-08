using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserOperationRequest
{
    public required XAmzTargetDeleteUser XAmzTarget { get; init; }
}
