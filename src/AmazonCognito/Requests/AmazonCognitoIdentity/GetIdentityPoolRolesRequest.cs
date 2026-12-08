using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the GetIdentityPoolRoles operation.
/// </summary>
public sealed record GetIdentityPoolRolesRequest
{
    public required XAmzTargetGetIdentityPoolRoles XAmzTarget { get; init; }
}
