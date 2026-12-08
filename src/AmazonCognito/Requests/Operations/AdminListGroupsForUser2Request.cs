using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminListGroupsForUser2 operation.
/// </summary>
public sealed record AdminListGroupsForUser2Request
{
    public required XAmzTargetAdminListGroupsForUser XAmzTarget { get; init; }
}
