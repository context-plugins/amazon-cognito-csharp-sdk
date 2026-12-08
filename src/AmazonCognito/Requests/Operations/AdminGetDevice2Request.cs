using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminGetDevice2 operation.
/// </summary>
public sealed record AdminGetDevice2Request
{
    public required XAmzTargetAdminGetDevice XAmzTarget { get; init; }
}
