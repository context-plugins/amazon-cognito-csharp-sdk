using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateGroup operation.
/// </summary>
public sealed record UpdateGroupOperationRequest
{
    public required XAmzTargetUpdateGroup XAmzTarget { get; init; }
}
