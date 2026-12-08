using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ConfirmForgotPassword operation.
/// </summary>
public sealed record ConfirmForgotPasswordOperationRequest
{
    public required XAmzTargetConfirmForgotPassword XAmzTarget { get; init; }
}
