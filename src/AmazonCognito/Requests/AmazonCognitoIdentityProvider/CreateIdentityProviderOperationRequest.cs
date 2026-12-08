using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateIdentityProvider operation.
/// </summary>
public sealed record CreateIdentityProviderOperationRequest
{
    public required XAmzTargetCreateIdentityProvider XAmzTarget { get; init; }
}
