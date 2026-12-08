using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateIdentityProvider operation.
/// </summary>
public sealed record UpdateIdentityProviderOperationRequest
{
    public required XAmzTargetUpdateIdentityProvider XAmzTarget { get; init; }
}
