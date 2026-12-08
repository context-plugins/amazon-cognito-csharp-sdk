using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeUserPoolDomain operation.
/// </summary>
public sealed record DescribeUserPoolDomainOperationRequest
{
    public required XAmzTargetDescribeUserPoolDomain XAmzTarget { get; init; }
}
