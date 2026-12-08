using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminUserGlobalSignOut2 operation.
/// </summary>
public sealed record AdminUserGlobalSignOut2Request
{
    public required XAmzTargetAdminUserGlobalSignOut XAmzTarget { get; init; }
}
