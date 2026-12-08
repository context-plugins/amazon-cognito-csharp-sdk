using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminRemoveUserFromGroup2 operation.
/// </summary>
public sealed record AdminRemoveUserFromGroup2Request
{
    public required XAmzTargetAdminRemoveUserFromGroup XAmzTarget { get; init; }
}
