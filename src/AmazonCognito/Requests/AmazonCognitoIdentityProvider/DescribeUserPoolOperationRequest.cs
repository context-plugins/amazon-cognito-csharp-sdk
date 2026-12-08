using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeUserPool operation.
/// </summary>
public sealed record DescribeUserPoolOperationRequest
{
    public required XAmzTargetDescribeUserPool XAmzTarget { get; init; }
}
