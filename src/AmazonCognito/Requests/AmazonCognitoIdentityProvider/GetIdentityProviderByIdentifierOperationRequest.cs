using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetIdentityProviderByIdentifier operation.
/// </summary>
public sealed record GetIdentityProviderByIdentifierOperationRequest
{
    public required XAmzTargetGetIdentityProviderByIdentifier XAmzTarget { get; init; }
}
