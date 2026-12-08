using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the MergeDeveloperIdentities operation.
/// </summary>
public sealed record MergeDeveloperIdentitiesRequest
{
    public required XAmzTargetMergeDeveloperIdentities XAmzTarget { get; init; }
}
