using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateAuthEventFeedback operation.
/// </summary>
public sealed record UpdateAuthEventFeedbackOperationRequest
{
    public required XAmzTargetUpdateAuthEventFeedback XAmzTarget { get; init; }
}
