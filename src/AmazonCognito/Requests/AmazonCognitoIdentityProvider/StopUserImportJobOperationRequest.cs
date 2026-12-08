using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the StopUserImportJob operation.
/// </summary>
public sealed record StopUserImportJobOperationRequest
{
    public required XAmzTargetStopUserImportJob XAmzTarget { get; init; }
}
