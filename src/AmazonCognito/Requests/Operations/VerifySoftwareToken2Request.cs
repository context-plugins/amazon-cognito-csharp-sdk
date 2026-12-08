using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the VerifySoftwareToken2 operation.
/// </summary>
public sealed record VerifySoftwareToken2Request
{
    public required XAmzTargetVerifySoftwareToken XAmzTarget { get; init; }
}
