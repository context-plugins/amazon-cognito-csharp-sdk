using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeResourceServer operation.
/// </summary>
public sealed record DescribeResourceServerOperationRequest
{
    public required XAmzTargetDescribeResourceServer XAmzTarget { get; init; }
}
