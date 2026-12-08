using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ForgetDevice2 operation.
/// </summary>
public sealed record ForgetDevice2Request
{
    public required XAmzTargetForgetDevice XAmzTarget { get; init; }
}
