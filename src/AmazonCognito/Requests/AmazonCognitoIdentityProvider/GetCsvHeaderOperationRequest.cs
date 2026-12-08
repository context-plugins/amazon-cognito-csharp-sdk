using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetCsvHeader operation.
/// </summary>
public sealed record GetCsvHeaderOperationRequest
{
    public required XAmzTargetGetCsvHeader XAmzTarget { get; init; }
}
