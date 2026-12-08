using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListUserPools operation.
/// </summary>
public sealed record ListUserPoolsOperationRequest
{
    public required XAmzTargetListUserPools XAmzTarget { get; init; }
}
