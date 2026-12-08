using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DescribeUserImportJob operation.
/// </summary>
public sealed record DescribeUserImportJobOperationRequest
{
    public required XAmzTargetDescribeUserImportJob XAmzTarget { get; init; }
}
