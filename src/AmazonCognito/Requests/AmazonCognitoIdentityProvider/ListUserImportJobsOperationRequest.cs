using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListUserImportJobs operation.
/// </summary>
public sealed record ListUserImportJobsOperationRequest
{
    public required XAmzTargetListUserImportJobs XAmzTarget { get; init; }
}
