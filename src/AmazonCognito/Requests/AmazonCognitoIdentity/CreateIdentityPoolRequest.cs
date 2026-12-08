using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the CreateIdentityPool operation.
/// </summary>
public sealed record CreateIdentityPoolRequest
{
    public required XAmzTargetCreateIdentityPool XAmzTarget { get; init; }
}
