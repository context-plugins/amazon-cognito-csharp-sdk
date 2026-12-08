using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListResourceServers operation.
/// </summary>
public sealed record ListResourceServersOperationRequest
{
    public required XAmzTargetListResourceServers XAmzTarget { get; init; }
}
