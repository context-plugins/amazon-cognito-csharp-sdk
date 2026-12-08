using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the DescribeIdentity operation.
/// </summary>
public sealed record DescribeIdentityRequest
{
    public required XAmzTargetDescribeIdentity XAmzTarget { get; init; }
}
