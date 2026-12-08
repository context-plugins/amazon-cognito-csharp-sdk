using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the MergeDeveloperIdentities2 operation.
/// </summary>
public sealed record MergeDeveloperIdentities2Request
{
    public required XAmzTargetMergeDeveloperIdentities XAmzTarget { get; init; }
}
