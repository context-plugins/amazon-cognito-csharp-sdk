using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SignUp operation.
/// </summary>
public sealed record SignUpOperationRequest
{
    public required XAmzTargetSignUp XAmzTarget { get; init; }
}
