using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminEnableUser2 operation.
/// </summary>
public sealed record AdminEnableUser2Request
{
    public required XAmzTargetAdminEnableUser XAmzTarget { get; init; }
}
