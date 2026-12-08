using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateResourceServer operation.
/// </summary>
public sealed record UpdateResourceServerOperationRequest
{
    public required XAmzTargetUpdateResourceServer XAmzTarget { get; init; }
}
