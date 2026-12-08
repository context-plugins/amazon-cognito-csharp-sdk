using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the RevokeToken operation.
/// </summary>
public sealed record RevokeTokenOperationRequest
{
    public required XAmzTargetRevokeToken XAmzTarget { get; init; }
}
