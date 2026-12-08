using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the DeleteWebAuthnCredential operation.
/// </summary>
public sealed record DeleteWebAuthnCredentialOperationRequest
{
    public required XAmzTargetDeleteWebAuthnCredential XAmzTarget { get; init; }
}
