using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListTagsForResource2 operation.
/// </summary>
public sealed record ListTagsForResource2Request
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
