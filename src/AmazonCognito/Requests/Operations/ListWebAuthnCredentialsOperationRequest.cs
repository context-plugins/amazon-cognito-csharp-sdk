using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ListWebAuthnCredentials operation.
/// </summary>
public sealed record ListWebAuthnCredentialsOperationRequest
{
    public required XAmzTargetListWebAuthnCredentials XAmzTarget { get; init; }
}
