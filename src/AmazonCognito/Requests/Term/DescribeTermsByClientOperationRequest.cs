using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Term;

/// <summary>
/// The inputs of the DescribeTermsByClient operation.
/// </summary>
public sealed record DescribeTermsByClientOperationRequest
{
    public required XAmzTargetDescribeTermsByClient XAmzTarget { get; init; }
}
