using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminResetUserPassword operation.
/// </summary>
public sealed record AdminResetUserPasswordOperationRequest
{
    public required XAmzTargetAdminResetUserPassword XAmzTarget { get; init; }
}
