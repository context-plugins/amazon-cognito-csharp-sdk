using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListGroups operation.
/// </summary>
public sealed record ListGroupsOperationRequest
{
    public required XAmzTargetListGroups XAmzTarget { get; init; }
}
