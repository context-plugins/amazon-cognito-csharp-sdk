using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminUpdateDeviceStatus operation.
/// </summary>
public sealed record AdminUpdateDeviceStatusOperationRequest
{
    public required XAmzTargetAdminUpdateDeviceStatus XAmzTarget { get; init; }
}
