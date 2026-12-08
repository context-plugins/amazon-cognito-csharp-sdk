using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the InitiateAuth operation.
/// </summary>
public sealed record InitiateAuthOperationRequest
{
    public required XAmzTargetInitiateAuth XAmzTarget { get; init; }
}
