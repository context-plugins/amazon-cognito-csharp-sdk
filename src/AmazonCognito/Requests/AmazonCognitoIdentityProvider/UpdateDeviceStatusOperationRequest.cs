using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateDeviceStatus operation.
/// </summary>
public sealed record UpdateDeviceStatusOperationRequest
{
    public required XAmzTargetUpdateDeviceStatus XAmzTarget { get; init; }
}
