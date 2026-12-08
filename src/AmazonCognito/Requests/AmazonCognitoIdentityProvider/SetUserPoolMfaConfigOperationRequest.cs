using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SetUserPoolMfaConfig operation.
/// </summary>
public sealed record SetUserPoolMfaConfigOperationRequest
{
    public required XAmzTargetSetUserPoolMfaConfig XAmzTarget { get; init; }
}
