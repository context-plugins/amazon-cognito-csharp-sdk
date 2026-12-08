using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GlobalSignOut operation.
/// </summary>
public sealed record GlobalSignOutOperationRequest
{
    public required XAmzTargetGlobalSignOut XAmzTarget { get; init; }
}
