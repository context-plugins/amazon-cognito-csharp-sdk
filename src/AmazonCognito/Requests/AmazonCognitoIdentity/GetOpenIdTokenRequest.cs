using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the GetOpenIdToken operation.
/// </summary>
public sealed record GetOpenIdTokenRequest
{
    public required XAmzTargetGetOpenIdToken XAmzTarget { get; init; }
}
