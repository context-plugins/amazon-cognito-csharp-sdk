using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminUpdateDeviceStatus2 operation.
/// </summary>
public sealed record AdminUpdateDeviceStatus2Request
{
    public required XAmzTargetAdminUpdateDeviceStatus XAmzTarget { get; init; }
}
