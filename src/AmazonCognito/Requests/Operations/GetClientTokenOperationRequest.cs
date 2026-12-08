using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetClientToken operation.
/// </summary>
public sealed record GetClientTokenOperationRequest
{
    public required XAmzTargetGetClientToken XAmzTarget { get; init; }
}
