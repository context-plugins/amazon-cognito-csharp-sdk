using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the UnlinkIdentity2 operation.
/// </summary>
public sealed record UnlinkIdentity2Request
{
    public required XAmzTargetUnlinkIdentity XAmzTarget { get; init; }
}
