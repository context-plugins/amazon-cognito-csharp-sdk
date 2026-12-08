using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ResendConfirmationCode operation.
/// </summary>
public sealed record ResendConfirmationCodeOperationRequest
{
    public required XAmzTargetResendConfirmationCode XAmzTarget { get; init; }
}
