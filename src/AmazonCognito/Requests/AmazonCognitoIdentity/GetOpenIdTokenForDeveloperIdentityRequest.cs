using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the GetOpenIdTokenForDeveloperIdentity operation.
/// </summary>
public sealed record GetOpenIdTokenForDeveloperIdentityRequest
{
    public required XAmzTargetGetOpenIdTokenForDeveloperIdentity XAmzTarget { get; init; }
}
