using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmDevice2 operation.
/// </summary>
public sealed record ConfirmDevice2Request
{
    public required XAmzTargetConfirmDevice XAmzTarget { get; init; }
}
