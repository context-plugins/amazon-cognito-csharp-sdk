using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ConfirmDevice operation.
/// </summary>
public sealed record ConfirmDeviceOperationRequest
{
    public required XAmzTargetConfirmDevice XAmzTarget { get; init; }
}
