using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminListUserAuthEvents2 operation.
/// </summary>
public sealed record AdminListUserAuthEvents2Request
{
    public required XAmzTargetAdminListUserAuthEvents XAmzTarget { get; init; }
}
