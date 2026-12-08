using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ChangePassword operation.
/// </summary>
public sealed record ChangePasswordOperationRequest
{
    public required XAmzTargetChangePassword XAmzTarget { get; init; }
}
