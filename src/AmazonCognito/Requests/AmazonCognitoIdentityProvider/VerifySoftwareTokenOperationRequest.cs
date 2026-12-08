using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the VerifySoftwareToken operation.
/// </summary>
public sealed record VerifySoftwareTokenOperationRequest
{
    public required XAmzTargetVerifySoftwareToken XAmzTarget { get; init; }
}
