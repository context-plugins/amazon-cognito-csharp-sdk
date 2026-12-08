using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ConfirmSignUp operation.
/// </summary>
public sealed record ConfirmSignUpOperationRequest
{
    public required XAmzTargetConfirmSignUp XAmzTarget { get; init; }
}
