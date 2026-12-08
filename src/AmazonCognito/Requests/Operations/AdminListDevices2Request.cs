using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminListDevices2 operation.
/// </summary>
public sealed record AdminListDevices2Request
{
    public required XAmzTargetAdminListDevices XAmzTarget { get; init; }
}
