using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetProvisionedLimit operation.
/// </summary>
public sealed record GetProvisionedLimitOperationRequest
{
    public required XAmzTargetGetProvisionedLimit XAmzTarget { get; init; }
}
