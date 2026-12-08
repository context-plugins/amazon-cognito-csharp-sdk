using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AssociateSoftwareToken operation.
/// </summary>
public sealed record AssociateSoftwareTokenOperationRequest
{
    public required XAmzTargetAssociateSoftwareToken XAmzTarget { get; init; }
}
