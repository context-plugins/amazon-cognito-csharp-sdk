using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteIdentityProvider operation.
/// </summary>
public sealed record DeleteIdentityProviderOperationRequest
{
    public required XAmzTargetDeleteIdentityProvider XAmzTarget { get; init; }
}
