using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminLinkProviderForUser2 operation.
/// </summary>
public sealed record AdminLinkProviderForUser2Request
{
    public required XAmzTargetAdminLinkProviderForUser XAmzTarget { get; init; }
}
