using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the DescribeIdentityPool operation.
/// </summary>
public sealed record DescribeIdentityPoolRequest
{
    public required XAmzTargetDescribeIdentityPool XAmzTarget { get; init; }
}
