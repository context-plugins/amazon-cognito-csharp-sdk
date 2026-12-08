using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Term;

/// <summary>
/// The inputs of the CreateTerms operation.
/// </summary>
public sealed record CreateTermsOperationRequest
{
    public required XAmzTargetAmazonCognitoIdentityProviderTermApi XAmzTarget { get; init; }
}
