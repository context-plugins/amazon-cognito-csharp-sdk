using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Term;

/// <summary>
/// The inputs of the DeleteTerms operation.
/// </summary>
public sealed record DeleteTermsOperationRequest
{
    public required XAmzTargetDeleteTerms XAmzTarget { get; init; }
}
