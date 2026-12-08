using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the ListIdentities operation.
/// </summary>
public sealed record ListIdentitiesRequest
{
    public required XAmzTargetListIdentities XAmzTarget { get; init; }
}
