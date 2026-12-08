using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetUserAttributeVerificationCode operation.
/// </summary>
public sealed record GetUserAttributeVerificationCodeOperationRequest
{
    public required XAmzTargetGetUserAttributeVerificationCode XAmzTarget { get; init; }
}
