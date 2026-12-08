using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Term;

/// <summary>
/// The inputs of the ListTerms operation.
/// </summary>
public sealed record ListTermsOperationRequest
{
    public required XAmzTargetListTerms XAmzTarget { get; init; }
}
