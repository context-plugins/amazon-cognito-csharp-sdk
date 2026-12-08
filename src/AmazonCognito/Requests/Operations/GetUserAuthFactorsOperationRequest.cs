using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetUserAuthFactors operation.
/// </summary>
public sealed record GetUserAuthFactorsOperationRequest
{
    public required XAmzTargetGetUserAuthFactors XAmzTarget { get; init; }
}
