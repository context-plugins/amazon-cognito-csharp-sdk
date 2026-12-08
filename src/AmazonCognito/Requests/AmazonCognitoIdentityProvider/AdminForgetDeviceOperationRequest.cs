using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminForgetDevice operation.
/// </summary>
public sealed record AdminForgetDeviceOperationRequest
{
    public required XAmzTargetAdminForgetDevice XAmzTarget { get; init; }
}
