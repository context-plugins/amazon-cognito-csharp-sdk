using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminCreateUser2 operation.
/// </summary>
public sealed record AdminCreateUser2Request
{
    public required XAmzTargetAdminCreateUser XAmzTarget { get; init; }
}
