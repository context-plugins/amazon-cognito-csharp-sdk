using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the LookupDeveloperIdentity2 operation.
/// </summary>
public sealed record LookupDeveloperIdentity2Request
{
    public required XAmzTargetLookupDeveloperIdentity XAmzTarget { get; init; }
}
