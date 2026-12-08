using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the StartWebAuthnRegistration operation.
/// </summary>
public sealed record StartWebAuthnRegistrationOperationRequest
{
    public required XAmzTargetStartWebAuthnRegistration XAmzTarget { get; init; }
}
