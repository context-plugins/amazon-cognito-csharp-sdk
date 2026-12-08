using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminDisableProviderForUser2 operation.
/// </summary>
public sealed record AdminDisableProviderForUser2Request
{
    public required XAmzTargetAdminDisableProviderForUser XAmzTarget { get; init; }
}
