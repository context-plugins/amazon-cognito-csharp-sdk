using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UntagResource2 operation.
/// </summary>
public sealed record UntagResource2Request
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
