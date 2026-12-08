using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteResourceServer operation.
/// </summary>
public sealed record DeleteResourceServerOperationRequest
{
    public required XAmzTargetDeleteResourceServer XAmzTarget { get; init; }
}
