using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the VerifyUserAttribute2 operation.
/// </summary>
public sealed record VerifyUserAttribute2Request
{
    public required XAmzTargetVerifyUserAttribute XAmzTarget { get; init; }
}
