using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the GetCredentialsForIdentity operation.
/// </summary>
public sealed record GetCredentialsForIdentityRequest
{
    public required XAmzTargetGetCredentialsForIdentity XAmzTarget { get; init; }
}
