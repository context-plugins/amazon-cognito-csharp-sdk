using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the ListIdentityPools operation.
/// </summary>
public sealed record ListIdentityPoolsRequest
{
    public required XAmzTargetListIdentityPools XAmzTarget { get; init; }
}
