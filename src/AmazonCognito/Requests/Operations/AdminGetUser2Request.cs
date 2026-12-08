using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminGetUser2 operation.
/// </summary>
public sealed record AdminGetUser2Request
{
    public required XAmzTargetAdminGetUser XAmzTarget { get; init; }
}
