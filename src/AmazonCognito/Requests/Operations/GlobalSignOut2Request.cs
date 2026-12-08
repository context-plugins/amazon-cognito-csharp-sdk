using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GlobalSignOut2 operation.
/// </summary>
public sealed record GlobalSignOut2Request
{
    public required XAmzTargetGlobalSignOut XAmzTarget { get; init; }
}
