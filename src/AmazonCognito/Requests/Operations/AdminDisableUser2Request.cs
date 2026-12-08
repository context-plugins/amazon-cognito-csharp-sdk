using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminDisableUser2 operation.
/// </summary>
public sealed record AdminDisableUser2Request
{
    public required XAmzTargetAdminDisableUser XAmzTarget { get; init; }
}
