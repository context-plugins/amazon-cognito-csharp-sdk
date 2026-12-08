using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Term;

/// <summary>
/// The inputs of the DescribeTerms operation.
/// </summary>
public sealed record DescribeTermsOperationRequest
{
    public required XAmzTargetDescribeTerms XAmzTarget { get; init; }
}
