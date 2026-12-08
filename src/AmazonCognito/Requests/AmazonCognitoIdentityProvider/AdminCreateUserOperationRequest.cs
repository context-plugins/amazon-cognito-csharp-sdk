using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminCreateUser operation.
/// </summary>
public sealed record AdminCreateUserOperationRequest
{
    public required XAmzTargetAdminCreateUser XAmzTarget { get; init; }
}
