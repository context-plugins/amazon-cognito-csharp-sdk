using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListIdentityProviders operation.
/// </summary>
public sealed record ListIdentityProvidersOperationRequest
{
    public required XAmzTargetListIdentityProviders XAmzTarget { get; init; }
}
