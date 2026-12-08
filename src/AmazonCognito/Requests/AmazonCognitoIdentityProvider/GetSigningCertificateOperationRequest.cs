using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetSigningCertificate operation.
/// </summary>
public sealed record GetSigningCertificateOperationRequest
{
    public required XAmzTargetGetSigningCertificate XAmzTarget { get; init; }
}
