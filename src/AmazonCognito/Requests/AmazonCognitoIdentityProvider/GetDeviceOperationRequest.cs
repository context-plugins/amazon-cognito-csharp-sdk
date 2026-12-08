using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetDevice operation.
/// </summary>
public sealed record GetDeviceOperationRequest
{
    public required XAmzTargetGetDevice XAmzTarget { get; init; }
}
