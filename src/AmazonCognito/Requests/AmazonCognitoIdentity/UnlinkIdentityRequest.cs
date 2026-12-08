using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the UnlinkIdentity operation.
/// </summary>
public sealed record UnlinkIdentityRequest
{
    public required XAmzTargetUnlinkIdentity XAmzTarget { get; init; }
}
