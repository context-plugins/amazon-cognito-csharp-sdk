using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminGetUserAuthFactors operation.
/// </summary>
public sealed record AdminGetUserAuthFactorsOperationRequest
{
    public required XAmzTargetAdminGetUserAuthFactors XAmzTarget { get; init; }
}
