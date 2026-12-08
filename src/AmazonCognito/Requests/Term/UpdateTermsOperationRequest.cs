using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Term;

/// <summary>
/// The inputs of the UpdateTerms operation.
/// </summary>
public sealed record UpdateTermsOperationRequest
{
    public required XAmzTargetUpdateTerms XAmzTarget { get; init; }
}
