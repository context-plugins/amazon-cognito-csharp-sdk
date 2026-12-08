using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminUpdateAuthEventFeedback operation.
/// </summary>
public sealed record AdminUpdateAuthEventFeedbackOperationRequest
{
    public required XAmzTargetAdminUpdateAuthEventFeedback XAmzTarget { get; init; }
}
