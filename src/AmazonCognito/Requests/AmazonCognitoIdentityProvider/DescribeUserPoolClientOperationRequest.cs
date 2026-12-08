using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeUserPoolClient operation.
/// </summary>
public sealed record DescribeUserPoolClientOperationRequest
{
    public required XAmzTargetDescribeUserPoolClient XAmzTarget { get; init; }
}
