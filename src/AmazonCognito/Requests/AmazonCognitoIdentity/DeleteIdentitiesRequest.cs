using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the DeleteIdentities operation.
/// </summary>
public sealed record DeleteIdentitiesRequest
{
    public required XAmzTargetDeleteIdentities XAmzTarget { get; init; }
}
