using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminDeleteUser2 operation.
/// </summary>
public sealed record AdminDeleteUser2Request
{
    public required XAmzTargetAdminDeleteUser XAmzTarget { get; init; }
}
