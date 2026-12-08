using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeRiskConfiguration operation.
/// </summary>
public sealed record DescribeRiskConfigurationOperationRequest
{
    public required XAmzTargetDescribeRiskConfiguration XAmzTarget { get; init; }
}
