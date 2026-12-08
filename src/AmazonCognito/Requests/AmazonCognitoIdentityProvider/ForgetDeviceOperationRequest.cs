using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ForgetDevice operation.
/// </summary>
public sealed record ForgetDeviceOperationRequest
{
    public required XAmzTargetForgetDevice XAmzTarget { get; init; }
}
