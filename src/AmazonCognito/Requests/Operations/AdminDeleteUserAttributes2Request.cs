using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminDeleteUserAttributes2 operation.
/// </summary>
public sealed record AdminDeleteUserAttributes2Request
{
    public required XAmzTargetAdminDeleteUserAttributes XAmzTarget { get; init; }
}
