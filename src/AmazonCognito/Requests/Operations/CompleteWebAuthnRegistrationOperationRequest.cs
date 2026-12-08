using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the CompleteWebAuthnRegistration operation.
/// </summary>
public sealed record CompleteWebAuthnRegistrationOperationRequest
{
    public required XAmzTargetCompleteWebAuthnRegistration XAmzTarget { get; init; }
}
