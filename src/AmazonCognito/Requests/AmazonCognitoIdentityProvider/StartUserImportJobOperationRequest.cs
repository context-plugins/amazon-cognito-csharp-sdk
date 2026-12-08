using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the StartUserImportJob operation.
/// </summary>
public sealed record StartUserImportJobOperationRequest
{
    public required XAmzTargetStartUserImportJob XAmzTarget { get; init; }
}
