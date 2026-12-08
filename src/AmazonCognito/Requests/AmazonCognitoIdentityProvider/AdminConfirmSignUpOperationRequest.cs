using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminConfirmSignUp operation.
/// </summary>
public sealed record AdminConfirmSignUpOperationRequest
{
    public required XAmzTargetAdminConfirmSignUp XAmzTarget { get; init; }
}
