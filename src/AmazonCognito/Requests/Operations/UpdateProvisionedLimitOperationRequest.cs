using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the UpdateProvisionedLimit operation.
/// </summary>
public sealed record UpdateProvisionedLimitOperationRequest
{
    public required XAmzTargetUpdateProvisionedLimit XAmzTarget { get; init; }
}
