using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetUserPoolMfaConfig operation.
/// </summary>
public sealed record GetUserPoolMfaConfigOperationRequest
{
    public required XAmzTargetGetUserPoolMfaConfig XAmzTarget { get; init; }
}
