using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminAddUserToGroup2 operation.
/// </summary>
public sealed record AdminAddUserToGroup2Request
{
    public required XAmzTargetAdminAddUserToGroup XAmzTarget { get; init; }
}
