using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ChangePassword2 operation.
/// </summary>
public sealed record ChangePassword2Request
{
    public required XAmzTargetChangePassword XAmzTarget { get; init; }
}
