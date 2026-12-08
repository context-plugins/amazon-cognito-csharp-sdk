using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminForgetDevice2 operation.
/// </summary>
public sealed record AdminForgetDevice2Request
{
    public required XAmzTargetAdminForgetDevice XAmzTarget { get; init; }
}
