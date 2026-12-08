using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ForgotPassword operation.
/// </summary>
public sealed record ForgotPasswordOperationRequest
{
    public required XAmzTargetForgotPassword XAmzTarget { get; init; }
}
