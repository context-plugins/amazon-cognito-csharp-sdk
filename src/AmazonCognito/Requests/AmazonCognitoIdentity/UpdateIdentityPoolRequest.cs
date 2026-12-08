using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the UpdateIdentityPool operation.
/// </summary>
public sealed record UpdateIdentityPoolRequest
{
    public required XAmzTargetUpdateIdentityPool XAmzTarget { get; init; }
}
