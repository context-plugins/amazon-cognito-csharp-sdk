using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the DeleteIdentityPool operation.
/// </summary>
public sealed record DeleteIdentityPoolRequest
{
    public required XAmzTargetDeleteIdentityPool XAmzTarget { get; init; }
}
