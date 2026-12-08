using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeIdentityProvider operation.
/// </summary>
public sealed record DescribeIdentityProviderOperationRequest
{
    public required XAmzTargetDescribeIdentityProvider XAmzTarget { get; init; }
}
