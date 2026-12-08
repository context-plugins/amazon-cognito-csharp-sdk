using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the SetIdentityPoolRoles operation.
/// </summary>
public sealed record SetIdentityPoolRolesRequest
{
    public required XAmzTargetSetIdentityPoolRoles XAmzTarget { get; init; }
}
