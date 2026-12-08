using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the UnlinkDeveloperIdentity operation.
/// </summary>
public sealed record UnlinkDeveloperIdentityRequest
{
    public required XAmzTargetUnlinkDeveloperIdentity XAmzTarget { get; init; }
}
