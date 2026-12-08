using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateResourceServer operation.
/// </summary>
public sealed record CreateResourceServerOperationRequest
{
    public required XAmzTargetCreateResourceServer XAmzTarget { get; init; }
}
