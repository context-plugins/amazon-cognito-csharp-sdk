using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the UnlinkDeveloperIdentity2 operation.
/// </summary>
public sealed record UnlinkDeveloperIdentity2Request
{
    public required XAmzTargetUnlinkDeveloperIdentity XAmzTarget { get; init; }
}
